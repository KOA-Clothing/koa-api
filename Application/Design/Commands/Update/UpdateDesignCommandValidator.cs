using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Update
{
    public class UpdateDesignCommandValidator : AbstractValidator<UpdateDesignCommand>
    {
        public UpdateDesignCommandValidator()
        {
            RuleFor(x => x.DesignId)
                .NotEmpty()
                .WithMessage("Design ID is required.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Name is required and must be less than 100 characters.");
        }
    }
}
