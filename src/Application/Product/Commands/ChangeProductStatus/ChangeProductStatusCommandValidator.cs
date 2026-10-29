using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductStatus
{
    public class ChangeProductStatusCommandValidator : AbstractValidator<ChangeProductStatusCommand>
    {
        public ChangeProductStatusCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ProductId must not be empty.");

            RuleFor(x => x.NewProductStatus)
                .IsInEnum()
                .WithMessage("Invalid product status value provided.");
        }
    }
}
