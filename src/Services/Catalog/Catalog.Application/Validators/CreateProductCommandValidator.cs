using FluentValidation;
using Catalog.Application.Commands;

namespace Catalog.Application.Validators;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required")
            .Length(2, 200).WithMessage("Product name must be between 2 and 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThanOrEqualTo(10000).WithMessage("Price cannot exceed 10,000");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU is required")
            .Length(1, 50).WithMessage("SKU must be between 1 and 50 characters")
            .Matches(@"^[A-Za-z0-9\-]+$").WithMessage("SKU can only contain alphanumeric characters and hyphens");

        RuleFor(x => x.InitialQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Initial quantity cannot be negative")
            .LessThanOrEqualTo(10000).WithMessage("Initial quantity cannot exceed 10,000 units");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder level cannot be negative")
            .LessThanOrEqualTo(1000).WithMessage("Reorder level cannot exceed 1,000 units");
    }
}

