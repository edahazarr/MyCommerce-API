
using FluentValidation;
using MyCommerce.API.DTOs;

namespace MyCommerce.API.Validators;

public class UpdateProductValidator
    : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(100)
            .WithMessage("Ürün adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Ürün fiyatı sıfırdan büyük olmalıdır.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stok negatif olamaz.");
    }
}
