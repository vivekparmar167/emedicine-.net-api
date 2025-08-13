using FluentValidation;
using emedicine.Models;

namespace emedicine.Validators
{
    public class UserValidator : AbstractValidator<users>
    {
        public UserValidator()
        {
            RuleFor(u => u.firstname)
                .NotEmpty().WithMessage("Firstname must not be empty.")
                .Length(2, 50).WithMessage("Firstname must be between 2 and 50 characters.")
                .Matches("^[a-zA-Z]+$").WithMessage("Firstname must only contain letters.");

            RuleFor(u => u.lastname)
                .NotEmpty().WithMessage("Lastname must not be empty.")
                .Length(2, 50).WithMessage("Lastname must be between 2 and 50 characters.")
                .Matches("^[a-zA-Z]+$").WithMessage("Lastname must only contain letters.");

            RuleFor(u => u.email)
                .NotEmpty().WithMessage("Email must not be empty.")
                .EmailAddress().WithMessage("Email format is not valid.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

            RuleFor(u => u.password)
                .NotEmpty().WithMessage("Password must not be empty.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$")
                .WithMessage("Password must be at least 8 characters and contain 1 uppercase, 1 lowercase, 1 digit, and 1 special character.");

            RuleFor(u => u.type)
                .NotEmpty().WithMessage("User type must not be empty.")
                .Must(t => t == "Admin" || t == "User")
                .WithMessage("User type must be either 'Admin' or 'User'.");

            RuleFor(u => u.status)
                .InclusiveBetween(0, 1)
                .WithMessage("Status must be 0 (inactive) or 1 (active).");
        }
    }
}
