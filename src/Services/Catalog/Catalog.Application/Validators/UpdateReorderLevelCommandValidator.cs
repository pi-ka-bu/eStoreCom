using FluentValidation;
using Catalog.Application.Commands;

namespace Catalog.Application.Validators;



public class UpdateReorderLevelCommandValidator : AbstractValidator<UpdateReorderLevelCommand>
{
    public UpdateReorderLevelCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than 0");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Reorder level cannot be negative")
            .LessThanOrEqualTo(1000)
            .WithMessage("Reorder level cannot exceed 1,000 units");
    }
}

