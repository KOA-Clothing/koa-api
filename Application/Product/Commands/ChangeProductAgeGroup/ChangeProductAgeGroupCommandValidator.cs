using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductAgeGroup
{
    public class ChangeProductAgeGroupCommandValidator : AbstractValidator<ChangeProductAgeGroupCommand>
    {
        public ChangeProductAgeGroupCommandValidator()
        {
            RuleFor(x => x.ProductId)
           .NotEmpty()
           .WithMessage("ProductId must not be empty.");

            RuleFor(x => x.NewAgeGroup)
                .IsInEnum()
                .WithMessage("Invalid age-group value provided.");
        }
    }
}
