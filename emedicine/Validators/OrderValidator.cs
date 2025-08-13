using FluentValidation;
using emedicine.Models;

namespace emedicine.Validators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            RuleFor(o => o.UserId)
                .GreaterThan(0).WithMessage("UserId must be a valid positive integer.");

            RuleFor(o => o.OrderNo)
                .NotEmpty().WithMessage("Order number must not be empty.")
                .Matches(@"^[A-Z0-9\-]+$").WithMessage("Order number must contain only uppercase letters, numbers, or dashes.")
                .Length(3, 50).WithMessage("Order number must be between 3 and 50 characters.");

            RuleFor(o => o.OrderTotal)
                .GreaterThanOrEqualTo(0).WithMessage("Order total must be a non-negative amount.");

            RuleFor(o => o.OrderStatus)
                .NotEmpty().WithMessage("Order status must not be empty.")
                .Must(status => status == "Pending" || status == "Confirmed" || status == "Shipped" || status == "Delivered" || status == "Cancelled")
                .WithMessage("Order status must be one of: Pending, Confirmed, Shipped, Delivered, Cancelled.");
        }
    }
}
