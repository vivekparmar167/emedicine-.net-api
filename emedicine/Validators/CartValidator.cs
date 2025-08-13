using FluentValidation;
using emedicine.Models;

namespace emedicine.Validators
{
    public class CartValidator : AbstractValidator<Cart>
    {
        public CartValidator()
        {
            RuleFor(c => c.UserId)
                .GreaterThan(0).WithMessage("UserId must be a positive integer.");

            RuleFor(c => c.MedicineId)
                .GreaterThan(0).WithMessage("MedicineId must be a positive integer.");

            RuleFor(c => c.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price cannot be negative.");

            RuleFor(c => c.Discount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount cannot be negative.")
                .LessThanOrEqualTo(c => c.UnitPrice).WithMessage("Discount cannot be more than unit price.");

            RuleFor(c => c.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be at least 1.");

            RuleFor(c => c.TotalPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Total price cannot be negative.")
                .Equal(c => (c.UnitPrice - c.Discount) * c.Quantity)
                .WithMessage("Total price must equal (UnitPrice - Discount) * Quantity.");

           
        }
    }
}
