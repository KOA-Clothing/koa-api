using Domain.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Orders.Commands.PlaceOrder
{
    public class DeliveryAddressDtoValidator : AbstractValidator<DeliveryAddressDto>
    {
        public DeliveryAddressDtoValidator()
        {
            // Scenario 1: Existing Address ID provided
            When(x => x.Id.HasValue, () =>
            {
                RuleFor(x => x.Id!.Value)
                    .NotEmpty()
                    .WithMessage("Invalid delivery address ID.");
            })
            // Scenario 2: New Address provided
            .Otherwise(() =>
            {
                RuleFor(x => x.Label)
                    .NotEmpty().WithMessage("Address label is required.")
                    .MaximumLength(100).WithMessage("Label cannot exceed 100 characters.");

                RuleFor(x => x.HouseNo)
                    .NotEmpty().WithMessage("House/Building number is required.")
                    .MaximumLength(20).WithMessage("House number cannot exceed 20 characters.");

                RuleFor(x => x.AddressLine1)
                    .NotEmpty().WithMessage("Address line 1 is required.")
                    .MaximumLength(255).WithMessage("Address line 1 cannot exceed 255 characters.");

                RuleFor(x => x.AddressLine2)
                    .MaximumLength(255).WithMessage("Address line 2 cannot exceed 255 characters.");

                RuleFor(x => x.City)
                    .NotEmpty().WithMessage("City is required.")
                    .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

                RuleFor(x => x.Province)
                    .NotEmpty().WithMessage("Province is required.")
                    .MaximumLength(100).WithMessage("Province cannot exceed 100 characters.");

                RuleFor(x => x.Zipcode)
                    .NotEmpty().WithMessage("Zipcode is required.")
                    .MaximumLength(20).WithMessage("Zipcode cannot exceed 20 characters.");

                RuleFor(x => x.Country)
                    .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");
            });
        }
    }
}
