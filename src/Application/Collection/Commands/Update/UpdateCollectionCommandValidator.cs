using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.Update
{
    public class UpdateCollectionCommandValidator : AbstractValidator<UpdateCollectionCommand>
    {
        public UpdateCollectionCommandValidator()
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

            RuleFor(x => x.CoverImageUrl)
                .Must(BeAValidUrl)
                .WithMessage("Cover image URL must be a valid HTTP or HTTPS URL.")
                .When(x => !string.IsNullOrWhiteSpace(x.CoverImageUrl));
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
