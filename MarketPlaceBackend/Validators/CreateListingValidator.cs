using FluentValidation;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models;

namespace MarketPlaceBackend.Validators;

public class CreateListingValidator : AbstractValidator<CreateListingDto>
{
    public CreateListingValidator()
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

        RuleFor(x => x.ListingType)
            .IsInEnum().WithMessage("El tipo de anuncio no es válido");

        RuleFor(x => x.Images)
            .NotEmpty().WithMessage("Debe haber al menos una imagen")
            .Must(images => images.Count <= 10).WithMessage("No se pueden agregar más de 10 imágenes")
            .Must(images => images != null && images.Count(img => img.IsPrimary) == 1)
            .WithMessage("Debe haber exactamente una imagen primaria");

        RuleForEach(x => x.Images)
            .SetValidator(new CreateListingImageValidator());
    }
}

public class CreateListingImageValidator : AbstractValidator<CreateListingImageDto>
{
    public CreateListingImageValidator()
    {
        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("La URL de la imagen es requerida")
            .Must(url => {
                if (string.IsNullOrWhiteSpace(url)) return false;
                // Try to decode URL-encoded characters and validate
                try
                {
                    var decoded = Uri.UnescapeDataString(url);
                    return Uri.TryCreate(decoded, UriKind.Absolute, out var uri) && 
                           (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
                }
                catch
                {
                    return Uri.TryCreate(url, UriKind.Absolute, out var uri) && 
                           (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
                }
            })
            .WithMessage("La URL de la imagen debe ser una URL HTTP o HTTPS válida");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("El orden de visualización debe ser mayor o igual a 0");
    }
}

