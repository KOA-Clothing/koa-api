using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Update
{
    public class UpdateColorCommandValidator : AbstractValidator<UpdateColorCommand>
    { 
        public UpdateColorCommandValidator()
        {
            RuleFor(x => x.ColorId)
                .NotEmpty().WithMessage("ColorId is required.");
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
            RuleFor(x => x.HexCode)
                .MaximumLength(7).WithMessage("HexCode must not exceed 7 characters.");
            RuleFor(x => x.SwatchImageUrl)
                .MaximumLength(500).WithMessage("SwatchImageUrl must not exceed 500 characters.");
        }
    }
}
