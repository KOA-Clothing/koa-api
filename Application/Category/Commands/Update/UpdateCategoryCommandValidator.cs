using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Update
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            RuleFor(x => x.SizeGuideUrl)
                .MaximumLength(500).WithMessage("Size guide URL must not exceed 500 characters.")
                .Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.SizeGuideUrl))
                .WithMessage("Size guide URL is not in a valid format.");

            RuleFor(x => x.SortOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Sort order must be greater than or equal to 0.");
        }

        private bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
