using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductGender
{
    public class ChangeProductGenderCommandValidator : AbstractValidator<ChangeProductGenderCommand>
    {
        public ChangeProductGenderCommandValidator()
        {
            RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("ProductId must not be empty.");

            RuleFor(x => x.NewGender)
                .IsInEnum()
                .WithMessage("Invalid gender value provided.");
        }
    }
}
