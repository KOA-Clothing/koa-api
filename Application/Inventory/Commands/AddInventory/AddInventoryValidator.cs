using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.AddInventory
{
    public class AddInventoryValidator : AbstractValidator<AddInventoryCommand>
    {
        public AddInventoryValidator()
        {
            RuleFor(x => x.InventoryId)
                .NotEmpty()
                .WithMessage("Inventory ID is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.");
        }
    }
}
