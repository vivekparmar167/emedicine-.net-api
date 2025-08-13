using FluentValidation;
using emedicine.Models;

namespace emedicine.Validators
{
    public class MedicineValidator : AbstractValidator<Medicine>
    {
        public MedicineValidator()
        {
            RuleFor(m => m.Name)
                .NotEmpty().WithMessage("Medicine name must not be empty.")
                .Length(2, 100).WithMessage("Medicine name must be between 2 and 100 characters.");

            RuleFor(m => m.Manufacturer)
                .NotEmpty().WithMessage("Manufacturer name must not be empty.")
                .Length(2, 100).WithMessage("Manufacturer name must be between 2 and 100 characters.");

            RuleFor(m => m.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be non-negative.");

            RuleFor(m => m.Discount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount must be non-negative.")
                .LessThanOrEqualTo(m => m.UnitPrice).WithMessage("Discount cannot exceed unit price.");

            RuleFor(m => m.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be at least 1.");

            RuleFor(m => m.ExpDate)
                .GreaterThan(DateTime.Now).WithMessage("Expiry date must be in the future.");

            RuleFor(m => m.ImageUrl)
                .NotEmpty().WithMessage("Image URL must not be empty.")
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("Image URL must be a valid URL.");

            RuleFor(m => m.Status)
                .NotEmpty().WithMessage("Status must not be empty.")
                .Must(status => status == "Active" || status == "Inactive")
                .WithMessage("Status must be either 'Active' or 'Inactive'.");
        }
    }
}
