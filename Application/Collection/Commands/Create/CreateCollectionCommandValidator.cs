using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.Create
{
    public class CreateCollectionCommandValidator : AbstractValidator<CreateCollectionCommand>
    {
        public CreateCollectionCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Collection name is required.")
                .MaximumLength(100)
                .WithMessage("Collection name must not exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description must not exceed 1000 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.ImageUrl)
                .Must(BeAValidUrl)
                .WithMessage("Image URL must be a valid HTTP or HTTPS URL.")
                .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
