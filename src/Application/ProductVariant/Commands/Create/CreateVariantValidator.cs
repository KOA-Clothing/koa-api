using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.Create
{
    public class CreateVariantValidator : AbstractValidator<CreateVariantCommand>
    {
        public CreateVariantValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required.");

            RuleFor(x => x.ColorId)
                .NotEmpty()
                .WithMessage("Color ID is required.");

            RuleFor(x => x.Size)
                .IsInEnum()
                .WithMessage("A valid clothing size must be specified.");

            RuleFor(x => x.Sku)
                .NotEmpty()
                .WithMessage("SKU is required.")
                .MaximumLength(100)
                .WithMessage("SKU must not exceed 100 characters.")
                .Matches(@"^[a-zA-Z0-9\-_]+$")
                .WithMessage("SKU can only contain alphanumeric characters, hyphens, and underscores.");
        }
    }
}
