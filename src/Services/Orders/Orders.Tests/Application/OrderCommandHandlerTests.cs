using Moq;
using Orders.Application.Commands;
using Orders.Application.Handlers;

namespace eStoreCom.Orders.Tests.Application;

public class OrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IOrderDomainService> _orderDomainServiceMock;
    private readonly CreateOrderCommandHandler _createHandler;
    private readonly UpdateOrderCommandHandler _updateHandler;
    private readonly CancelOrderCommandHandler _cancelHandler;

    public OrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _orderDomainServiceMock = new Mock<IOrderDomainService>();

        var serviceProvider = new ServiceCollection()
            .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommandHandler).Assembly))
            .BuildServiceProvider();

        _createHandler = new CreateOrderCommandHandler(_orderRepositoryMock.Object, _orderDomainServiceMock.Object);
        _updateHandler = new UpdateOrderCommandHandler(_orderRepositoryMock.Object, _orderDomainServiceMock.Object);
        _cancelHandler = new CancelOrderCommandHandler(_orderRepositoryMock.Object, _orderDomainServiceMock.Object);
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WithValidCommand_ShouldCreateOrder()
    {

        var command = new CreateOrderCommand
        {
            CustomerId = "CUST-001",
            Items = new[]
            {
                new CreateOrderItemDto { ProductId = 1, Quantity = 1, UnitPrice = 1299.99m, Currency = "USD" },
                new CreateOrderItemDto { ProductId = 2, Quantity = 2, UnitPrice = 29.99m, Currency = "USD" }
            }
        };

        var createdOrder = Order.Create(
            CustomerId.Create(command.CustomerId)!,
            command.Items.Select(item => OrderItem.Create(
                item.ProductId,
                $"Product {item.ProductId}",
                item.Quantity,
                Money.Create(item.UnitPrice, item.Currency)
            )).ToArray()
        );

        _orderDomainServiceMock.Setup(s => s.IsProductAvailableAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _orderDomainServiceMock.Setup(s => s.GetProductPriceAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((int productId, CancellationToken _) => productId == 1 ? 1299.99m : 29.99m);

        _orderDomainServiceMock.Setup(s => s.GetProductNameAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((int productId, CancellationToken _) => $"Product {productId}");

        _orderRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdOrder);

        var result = await _createHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.CustomerId.Value.Should().Be(command.CustomerId);
        result.Items.Should().HaveCount(2);
        result.Status.Should().Be(OrderStatus.Pending);
        result.TotalAmount.Amount.Should().Be(1359.97m); // 1299.99 + 59.98

        _orderRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WithUnavailableProduct_ShouldThrowException()
    {

        var command = new CreateOrderCommand
        {
            CustomerId = "CUST-001",
            Items = new[]
            {
                new CreateOrderItemDto { ProductId = 1, Quantity = 1, UnitPrice = 1299.99m, Currency = "USD" }
            }
        };

        _orderDomainServiceMock.Setup(s => s.IsProductAvailableAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false); // Product not available

        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() =>
            _createHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task CreateOrderCommandHandler_WithEmptyItems_ShouldThrowValidationException()
    {

        var command = new CreateOrderCommand
        {
            CustomerId = "CUST-001",
            Items = Array.Empty<CreateOrderItemDto>()
        };

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            _createHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateOrderCommandHandler_WithValidCommand_ShouldUpdateOrder()
    {

        var existingOrder = CreateTestOrder();
        var command = new UpdateOrderCommand
        {
            Id = existingOrder.Id,
            CustomerId = "UPDATED-CUST-001",
            Items = new[]
            {
                new UpdateOrderItemDto { ProductId = 1, Quantity = 2, UnitPrice = 1299.99m, Currency = "USD" },
                new UpdateOrderItemDto { ProductId = 3, Quantity = 1, UnitPrice = 89.99m, Currency = "USD" }
            }
        };

        _orderRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOrder);

        _orderDomainServiceMock.Setup(s => s.CanOrderBeModifiedAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _orderRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order o, CancellationToken _) => o);

        var result = await _updateHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.CustomerId.Value.Should().Be(command.CustomerId);
        result.Items.Should().HaveCount(2);

        _orderRepositoryMock.Verify(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
        _orderRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateOrderCommandHandler_WithNonModifiableOrder_ShouldThrowException()
    {

        var command = new UpdateOrderCommand
        {
            Id = 1,
            CustomerId = "CUST-001",
            Items = Array.Empty<UpdateOrderItemDto>()
        };

        _orderRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateTestOrder());

        _orderDomainServiceMock.Setup(s => s.CanOrderBeModifiedAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false); // Cannot be modified

        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() =>
            _updateHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task CancelOrderCommandHandler_WithValidCommand_ShouldCancelOrder()
    {

        var order = CreateTestOrder();
        var command = new CancelOrderCommand
        {
            Id = order.Id,
            Reason = "Customer requested cancellation"
        };

        _orderRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        _orderDomainServiceMock.Setup(s => s.CanOrderBeModifiedAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _orderRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order o, CancellationToken _) => o);

        var result = await _cancelHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Status.Should().Be(OrderStatus.Cancelled);
        result.CancellationReason.Should().Be(command.Reason);

        _orderRepositoryMock.Verify(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
        _orderRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelOrderCommandHandler_WithNonModifiableOrder_ShouldThrowException()
    {

        var command = new CancelOrderCommand
        {
            Id = 1,
            Reason = "Customer requested cancellation"
        };

        _orderRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateTestOrder());

        _orderDomainServiceMock.Setup(s => s.CanOrderBeModifiedAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false); // Cannot be modified

        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() =>
            _cancelHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task CancelOrderCommandHandler_WithEmptyReason_ShouldThrowValidationException()
    {

        var command = new CancelOrderCommand
        {
            Id = 1,
            Reason = "" // Empty reason
        };

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            _cancelHandler.Handle(command, CancellationToken.None));
    }

    private static Order CreateTestOrder()
    {
        return Order.Create(
            CustomerId.Create("CUST-001")!,
            new[]
            {
                OrderItem.Create(1, "Laptop", 1, Money.Create(1299.99m, "USD")),
                OrderItem.Create(2, "Mouse", 2, Money.Create(29.99m, "USD"))
            }
        );
    }
}

