using FluentValidation;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models;

namespace MarketPlaceBackend.Validators;

public class UpdateListingValidator : AbstractValidator<UpdateListingDto>
{
    public UpdateListingValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es requerido")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0")
            .LessThanOrEqualTo(999999.99m).WithMessage("El precio no puede exceder 999,999.99");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría es requerida")
            .Must(category => ProductCategories.GetAll().Contains(category))
            .WithMessage("La categoría no es válida");

        RuleFor(x => x.Condition)
            .NotEmpty().WithMessage("La condición es requerida")
            .Must(condition => new[] { "New", "Used", "Refurbished" }.Contains(condition))
            .WithMessage("La condición debe ser: New, Used o Refurbished");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("La ubicación no puede exceder 200 caracteres");
    }
}

