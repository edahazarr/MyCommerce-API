using FluentValidation;
using MyCommerce.API.DTOs;
using MyCommerce.API.Features.Products.Commands;

namespace MyCommerce.API.Validators;

public class UpdateProductCommandValidator
    : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator(
        IValidator<UpdateProductDto> dtoValidator)
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Ürün ID pozitif olmalıdır.");

        RuleFor(x => x.Dto)
            .NotNull()
            .SetValidator(dtoValidator);
    }
}
