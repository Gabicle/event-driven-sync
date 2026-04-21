using FluentValidation;

namespace ProductService.Features.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
  public UpdateProductValidator()
  {
    RuleFor(x => x.Name)
        .NotEmpty()
        .WithMessage("Product name is required")
        .MaximumLength(200)
        .WithMessage("Product name cannot exceed 200 characters");

    RuleFor(x => x.Description)
        .MaximumLength(1000)
        .WithMessage("Description cannot exceed 1000 characters");

    RuleFor(x => x.Price)
        .GreaterThan(0)
        .WithMessage("Price must be greater than zero");

    RuleFor(x => x.Category)
        .NotEmpty()
        .WithMessage("Category is required")
        .MaximumLength(100)
        .WithMessage("Category cannot exceed 100 characters");
  }
}