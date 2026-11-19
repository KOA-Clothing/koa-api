using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Orders.Commands.PlaceOrder
{
    public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
    {
        public PlaceOrderCommandValidator()
        {
            RuleFor(x => x.DeliveryAddress)
                .NotNull()
                .WithMessage("Delivery address is required.")
                .SetValidator(new DeliveryAddressDtoValidator()!);

            RuleFor(x => x.Items)
                .NotEmpty()
                .WithMessage("Order must contain at least one item.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Item quantity must be greater than zero.");

                item.RuleFor(i => i.InventoryId)
                    .NotEmpty()
                    .WithMessage("Valid inventory item must be selected.");
            });
        }
    }
}
