using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.LinkDesign
{
    public class LinkDesignCommandValidator : AbstractValidator<LinkDesignCommand>
    {
        public LinkDesignCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ProductId is required.");

            RuleFor(x => x.DesignId)
               .NotEmpty()
               .WithMessage("DesignId is required.");
        }
    }
}
