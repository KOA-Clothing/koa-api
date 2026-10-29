using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.UnlinkDesign
{
    public class UnlinkDesignCommandValidator : AbstractValidator<UnlinkDesignCommand>
    {
        public UnlinkDesignCommandValidator()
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
