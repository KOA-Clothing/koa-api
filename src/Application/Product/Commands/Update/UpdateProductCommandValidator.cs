using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.Update
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.ProductId)
            .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.SizeGuide)
                .MaximumLength(500);

            RuleFor(x => x.CostPrice)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.SellingPrice)
                .GreaterThanOrEqualTo(0);

            // Optional business rule: ensure selling price is not less than cost price
            // RuleFor(x => x.SellingPrice)
            //     .GreaterThanOrEqualTo(x => x.CostPrice)
            //     .WithMessage("Selling price cannot be less than cost price.");

            RuleFor(x => x.Material)
            .MaximumLength(100);

            RuleFor(x => x.DiscountPercentage)
                .InclusiveBetween(0, 100)
                .WithMessage("Discount percentage must be between 0 and 100.");

            RuleFor(x => x.MetaTitle)
                .MaximumLength(150);

            RuleFor(x => x.MetaDescription)
                .MaximumLength(300);
        }
    }
}
