using Application.Users.Commands.CreateAddress;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Address.Commands.Update
{
    public class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
    {
        public UpdateAddressCommandValidator()
        {
            RuleFor(x => x.AddressId)
                .NotEmpty()
                .WithMessage("Id is required.");

            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("Label is required.")
                .MaximumLength(100)
                .WithMessage("Label cannot exceed 100 characters.");

            RuleFor(x => x.HouseNo)
                .NotEmpty()
                .WithMessage("House/Building number is required.")
                .MaximumLength(50)
                .WithMessage("House number cannot exceed 50 characters.");

            RuleFor(x => x.AddressLine1)
                .NotEmpty()
                .WithMessage("Address Line 1 is required.")
                .MaximumLength(255)
                .WithMessage("Address Line 1 cannot exceed 255 characters.");

            RuleFor(x => x.AddressLine2)
                .MaximumLength(255)
                .WithMessage("Address Line 2 cannot exceed 255 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.AddressLine2));

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("City is required.")
                .MaximumLength(100)
                .WithMessage("City cannot exceed 100 characters.");

            RuleFor(x => x.Province)
                .NotEmpty()
                .WithMessage("Province/State is required.")
                .MaximumLength(100)
                .WithMessage("Province cannot exceed 100 characters.");

            RuleFor(x => x.Zipcode)
                .NotEmpty()
                .WithMessage("Postal/ZIP code is required.")
                .MaximumLength(20)
                .WithMessage("Postal code cannot exceed 20 characters.")
                .Matches(@"^[a-zA-Z0-9\s-]+$")
                .WithMessage("Postal code contains invalid characters.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Invalid address type specified.");
        }
    }
}