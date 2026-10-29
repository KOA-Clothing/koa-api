using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Create
{
    public class CreateColorcommandValidator : AbstractValidator<CreateColorCommand>
    {
        public CreateColorcommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
        }
    }
}
