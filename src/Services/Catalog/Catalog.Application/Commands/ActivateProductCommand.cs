using MediatR;

namespace Catalog.Application.Commands;

public record ActivateProductCommand(int Id) : IRequest<bool>;

