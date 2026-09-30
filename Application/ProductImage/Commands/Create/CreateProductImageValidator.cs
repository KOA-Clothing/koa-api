using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Commands.Create
{
    public class CreateProductImageValidator : AbstractValidator<CreateProductImageCommand>
    {
        public CreateProductImageValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required.");

            RuleFor(x => x.ColorId)
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("Color ID must be a valid GUID if provided.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty()
                .WithMessage("Image URL is required.")
                .MaximumLength(1000)
                .WithMessage("Image URL must not exceed 1000 characters.")
                .Must(BeAValidUrl)
                .WithMessage("Image URL must be a valid absolute URL.");

            RuleFor(x => x.AltText)
                .MaximumLength(255)
                .WithMessage("Alt text must not exceed 255 characters.")
                .When(x => !string.IsNullOrEmpty(x.AltText));
        }

        private static bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
