using System.Text.RegularExpressions;

namespace Tax990.SDK.Helpers;

public static partial class EinValidator
{
    private static readonly Regex EinPattern = new(@"^(\d{9}|\d{2}-\d{7})$", RegexOptions.Compiled);

    public static bool Validate(string ein)
    {
        return !string.IsNullOrWhiteSpace(ein) && EinPattern.IsMatch(ein);
    }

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
