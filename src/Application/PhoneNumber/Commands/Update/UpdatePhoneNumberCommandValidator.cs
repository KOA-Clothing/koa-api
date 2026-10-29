using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Update
{
    public class UpdatePhoneNumberCommandValidator : AbstractValidator<UpdatePhoneNumberCommand>
    {
        public UpdatePhoneNumberCommandValidator()
        {
            RuleFor(x => x.PhoneNumberId)
                .NotEmpty()
                .WithMessage("Id is required.");

            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("Label is required.")
                .MaximumLength(100)
                .WithMessage("Label cannot exceed 100 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^[1-9]\d{8}$").WithMessage("Phone number must contain exactly 9 digits and should not start with 0 (e.g., 771234567).");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid phone number type specified.");
        }
    }
}
