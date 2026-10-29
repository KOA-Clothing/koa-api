using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.SetLowStockThreshold
{
    public class SetLowStockThresholdValidator : AbstractValidator<SetLowStockThresholdCommand>
    {
        public SetLowStockThresholdValidator()
        {
            RuleFor(x => x.InventoryId)
                .NotEmpty()
                .WithMessage("Inventory ID is required.");

            RuleFor(x => x.LowStockThreshold)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Low stock threshold must be greater than or equal to zero.");
        }
    }
}
