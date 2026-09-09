using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Create
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(x => x.SizeGuideUrl)
                .MaximumLength(500).WithMessage("Size guide URL must not exceed 500 characters.")
                .Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.SizeGuideUrl))
                .WithMessage("Size guide URL is not in a valid format.");
        }

        private bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
