using System.Text.RegularExpressions;

namespace Tax990.SDK.Helpers;

/// <summary>
/// Utility methods for validating and formatting Employer Identification Numbers (EIN).
/// </summary>
public static partial class EinValidator
{
    private static readonly Regex EinPattern = new(@"^(\d{9}|\d{2}-\d{7})$", RegexOptions.Compiled);

    /// <summary>
    /// Validates that the given string is a valid EIN format (9 digits, with or without dash).
    /// </summary>
    public static bool Validate(string ein)
    {
        return !string.IsNullOrWhiteSpace(ein) && EinPattern.IsMatch(ein);
    }

    /// <summary>
    /// Formats an EIN as XX-XXXXXXX. Throws if the input is invalid.
    /// </summary>
    public static string Format(string ein)
    {
        if (string.IsNullOrWhiteSpace(ein))
            throw new ArgumentException("EIN cannot be empty.", nameof(ein));

        var digits = ein.Replace("-", "");
        if (digits.Length != 9 || !digits.All(char.IsDigit))
            throw new ArgumentException($"Invalid EIN: {ein}. Expected 9 digits.", nameof(ein));

        return $"{digits[..2]}-{digits[2..]}";
    }
}
