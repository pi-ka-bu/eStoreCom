using MediatR;

namespace Catalog.Application.Commands;

public record DeactivateProductCommand(int Id) : IRequest<bool>;

