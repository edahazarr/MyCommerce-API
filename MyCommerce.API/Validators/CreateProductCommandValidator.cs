using FluentValidation;
using MyCommerce.API.DTOs;
using MyCommerce.API.Features.Products.Commands;

namespace MyCommerce.API.Validators;

public class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator(
        IValidator<CreateProductDto> dtoValidator)
    {
        RuleFor(x => x.Dto)
            .NotNull()
            .SetValidator(dtoValidator);
    }
}
