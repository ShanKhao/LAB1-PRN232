using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.LMS.Services.Validators;

/// <summary>
/// Custom validation attribute for FPTU student code format.
/// Valid examples: SE19886, CE18793, GD20123
/// Pattern: 2 uppercase letters followed by 5 digits.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class FptuStudentCodeAttribute : ValidationAttribute
{
    private static readonly Regex _pattern = new(@"^[A-Z]{2}\d{5}$", RegexOptions.Compiled);

    public FptuStudentCodeAttribute()
        : base("Invalid FPTU student code format. Expected format: XX99999 (e.g. SE19886, CE18793).")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is null) return ValidationResult.Success; // Let [Required] handle nulls

        var strVal = value.ToString() ?? string.Empty;
        if (_pattern.IsMatch(strVal))
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage, new[] { ctx.MemberName ?? string.Empty });
    }
}
