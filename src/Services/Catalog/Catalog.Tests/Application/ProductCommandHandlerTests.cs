using Moq;
using Catalog.Application.Commands;
using Catalog.Application.Handlers;

namespace eStoreCom.Catalog.Tests.Application;

public class ProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly CreateProductCommandHandler _createHandler;
    private readonly UpdateProductCommandHandler _updateHandler;
    private readonly AddStockCommandHandler _addStockHandler;
    private readonly RemoveStockCommandHandler _removeStockHandler;

    public ProductCommandHandlerTests()
    {
        _productRepositoryMock = new Mock<IProductRepository>();

        var serviceProvider = new ServiceCollection()
            .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductCommandHandler).Assembly))
            .BuildServiceProvider();

        _createHandler = new CreateProductCommandHandler(_productRepositoryMock.Object);
        _updateHandler = new UpdateProductCommandHandler(_productRepositoryMock.Object);
        _addStockHandler = new AddStockCommandHandler(_productRepositoryMock.Object);
        _removeStockHandler = new RemoveStockCommandHandler(_productRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateProductCommandHandler_WithValidCommand_ShouldCreateProduct()
    {

        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Currency = "USD",
            Sku = "TEST-001",
            InitialQuantity = 10,
            ReorderLevel = 5
        };

        var createdProduct = Product.Create(
            ProductName.Create(command.Name)!,
            command.Description,
            Money.Create(command.Price, command.Currency),
            Sku.Create(command.Sku)!,
            command.InitialQuantity,
            command.ReorderLevel
        );

        _productRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdProduct);

        var result = await _createHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Name.Value.Should().Be(command.Name);
        result.Price.Amount.Should().Be(command.Price);
        result.Sku.Value.Should().Be(command.Sku);
        result.Quantity.Should().Be(command.InitialQuantity);
        result.ReorderLevel.Should().Be(command.ReorderLevel);

        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProductCommandHandler_WithInvalidPrice_ShouldThrowValidationException()
    {

        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = -10.00m, // Invalid negative price
            Currency = "USD",
            Sku = "TEST-001",
            InitialQuantity = 10,
            ReorderLevel = 5
        };

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            _createHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateProductCommandHandler_WithValidCommand_ShouldUpdateProduct()
    {

        var existingProduct = CreateTestProduct();
        var command = new UpdateProductCommand
        {
            Id = existingProduct.Id,
            Name = "Updated Product Name",
            Description = "Updated Description",
            Price = 149.99m,
            Sku = "UPDATED-001",
            IsActive = false
        };

        _productRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        _productRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var result = await _updateHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Name.Value.Should().Be(command.Name);
        result.Description.Should().Be(command.Description);
        result.Price.Amount.Should().Be(command.Price);
        result.Sku.Value.Should().Be(command.Sku);
        result.IsActive.Should().Be(command.IsActive);

        _productRepositoryMock.Verify(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
        _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProductCommandHandler_WithNonExistentProduct_ShouldThrowException()
    {

        var command = new UpdateProductCommand
        {
            Id = 999,
            Name = "Updated Product",
            Price = 99.99m,
            Sku = "UPDATED-001",
            IsActive = true
        };

        _productRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() =>
            _updateHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task AddStockCommandHandler_WithValidCommand_ShouldAddStock()
    {

        var product = CreateTestProduct();
        var command = new AddStockCommand
        {
            ProductId = product.Id,
            Quantity = 5,
            Reason = "Test stock addition"
        };

        _productRepositoryMock.Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _productRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var result = await _addStockHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Quantity.Should().Be(product.Quantity + command.Quantity);

        _productRepositoryMock.Verify(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()), Times.Once);
        _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddStockCommandHandler_WithNegativeQuantity_ShouldThrowValidationException()
    {

        var command = new AddStockCommand
        {
            ProductId = 1,
            Quantity = -5, // Invalid negative quantity
            Reason = "Test"
        };

        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            _addStockHandler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task RemoveStockCommandHandler_WithValidCommand_ShouldRemoveStock()
    {

        var product = CreateTestProduct();
        var command = new RemoveStockCommand
        {
            ProductId = product.Id,
            Quantity = 3,
            Reason = "Test stock removal"
        };

        _productRepositoryMock.Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _productRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var result = await _removeStockHandler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Quantity.Should().Be(product.Quantity - command.Quantity);

        _productRepositoryMock.Verify(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()), Times.Once);
        _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveStockCommandHandler_WithInsufficientStock_ShouldThrowDomainException()
    {

        var product = CreateTestProduct();
        var command = new RemoveStockCommand
        {
            ProductId = product.Id,
            Quantity = product.Quantity + 10, // More than available
            Reason = "Test"
        };

        _productRepositoryMock.Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() =>
            _removeStockHandler.Handle(command, CancellationToken.None));
    }

    private static Product CreateTestProduct()
    {
        return Product.Create(
            ProductName.Create("Test Product")!,
            "Test Description",
            Money.Create(99.99m, "USD"),
            Sku.Create("TEST-001")!,
            10,
            5
        );
    }
}

