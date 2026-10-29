using Application.Users.Commands.CreateAddress;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.ChangeDefaultAddress
{
    public class ChangeDefaultAddressCommandValidator : AbstractValidator<ChangeDefaultAddressCommand>
    {
        public ChangeDefaultAddressCommandValidator()
        {
            RuleFor(x => x.NewDefaultAddressId)
                .NotEmpty()
                .WithMessage("ID of the new default address is required.");
        }
    }
}
