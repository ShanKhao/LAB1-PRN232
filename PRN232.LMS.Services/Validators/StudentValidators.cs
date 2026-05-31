using FluentValidation;
using PRN232.LMS.Services.RequestModels;

namespace PRN232.LMS.Services.Validators;

/// <summary>
/// FluentValidation validator for StudentCreateRequest.
/// Demonstrates FluentValidation usage as required by Lab 2.
/// </summary>
public class StudentCreateRequestValidator : AbstractValidator<StudentCreateRequest>
{
    public StudentCreateRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(2, 100).WithMessage("Full name must be between 2 and 100 characters.")
            .Matches(@"^[\p{L}\s]+$").WithMessage("Full name must contain only letters and spaces.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.")
            .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("Date of birth is not realistic.");
    }
}

/// <summary>
/// FluentValidation validator for StudentUpdateRequest.
/// </summary>
public class StudentUpdateRequestValidator : AbstractValidator<StudentUpdateRequest>
{
    public StudentUpdateRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(2, 100).WithMessage("Full name must be between 2 and 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.");
    }
}
