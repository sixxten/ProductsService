using FluentValidation;
using ProductsApi.Models;

namespace ProductsApi.Validators;

public class ProductFilterDtoValidator : AbstractValidator<ProductFilterDto>
{
    public ProductFilterDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Warehouse).GreaterThan(0).When(x => x.Warehouse != null);
        RuleFor(x => x.CreatedTo)
            .Must((filter, createdTo) => createdTo >= filter.CreatedFrom)
            .When(x => x.CreatedFrom != null && x.CreatedTo != null)
            .WithMessage("CreatedTo must be greater than or equal to CreatedFrom");
    }
}
