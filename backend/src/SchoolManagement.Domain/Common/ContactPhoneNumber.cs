namespace SchoolManagement.Domain.Common;

/// <summary>
/// Validates and normalises a parent's or guardian's phone number, which may be foreign: some parents live abroad
/// (project lead, 2026-12-03). A Nigerian number is judged and stored exactly as <see cref="NigerianPhoneNumber"/> does,
/// so duplicate matching against numbers already on file is unchanged; any other number must carry its country code
/// and is stored as <c>+</c> and its digits.
/// </summary>
/// <remarks>
/// Accepted after dropping spaces of any kind, dashes, dots and brackets: the two Nigerian forms; <c>234</c> and 10
/// digits; or a country code and number of 8 to 15 digits in all (the E.164 limit) written with a leading <c>+</c> or
/// <c>00</c>, or of 11 to 15 digits written with neither. A <c>+234</c> number is still held to the Nigerian length. A foreign number
/// written without its country code is refused, because nobody in Nigeria could dial it, and an 11-digit one starting
/// with 0 reads as Nigerian.
/// </remarks>
public static class ContactPhoneNumber
{
    /// <summary>The message for a number this type refuses.</summary>
    public const string Hint =
        "Enter a Nigerian number such as 08031234567, or a number abroad with its country code, such as +447911123456.";

    private const int MinDigits = 8;
    private const int MaxDigits = 15;

    // Unmarked, ten digits is more likely a Nigerian number missing its 0 than a country code and number.
    private const int MinUnmarkedDigits = 11;

    /// <summary>Attempts to validate and normalise <paramref name="raw"/>.</summary>
    /// <param name="raw">The number as typed.</param>
    /// <param name="normalized">The stored form on success; <see cref="string.Empty"/> on failure.</param>
    /// <returns><see langword="true"/> when <paramref name="raw"/> is a number this type accepts.</returns>
    public static bool TryNormalize(string? raw, out string normalized)
    {
        var tidy = string.Concat((raw ?? string.Empty)
            .Where(character => !char.IsWhiteSpace(character) && character is not ('-' or '.' or '(' or ')')));
        if (NigerianPhoneNumber.TryNormalize(tidy, out normalized))
        {
            return true;
        }

        var marked = tidy.StartsWith('+') || tidy.StartsWith("00", StringComparison.Ordinal);
        var digits = tidy.StartsWith('+') ? tidy[1..]
            : marked ? tidy[2..]
            : tidy;

        normalized = string.Empty;
        if (digits.Length < (marked ? MinDigits : MinUnmarkedDigits) || digits.Length > MaxDigits
            || !digits.All(char.IsAsciiDigit) || digits[0] == '0')
        {
            return false;
        }

        if (digits.StartsWith("234", StringComparison.Ordinal))
        {
            return NigerianPhoneNumber.TryNormalize("+" + digits, out normalized);
        }

        normalized = "+" + digits;
        return true;
    }
}
