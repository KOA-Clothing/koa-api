using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Create
{
    public class CreateDesignCommandValidator : AbstractValidator<CreateDesignCommand>
    {
        public CreateDesignCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters."); 
        }
    }
}
