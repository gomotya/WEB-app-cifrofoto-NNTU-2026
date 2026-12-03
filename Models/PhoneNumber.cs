namespace Cifrofoto.Coursework.Models;

internal static class PhoneNumber
{
    public static string Normalize(string value)
    {
        var trimmed = value.Trim();
        var compact = string.Concat(trimmed.Where(c => !char.IsWhiteSpace(c) && c is not ('(' or ')' or '-')));
        var digits = compact.StartsWith('+') ? compact[1..] : compact;

        if (digits.Length == 11 && digits.All(char.IsAsciiDigit) &&
            (digits[0] == '7' || (digits[0] == '8' && !compact.StartsWith('+'))))
            return "+7" + digits[1..];

        return trimmed;
    }

    public static string SearchKey(string value) =>
        string.Concat(Normalize(value).Where(c => !char.IsWhiteSpace(c) && c is not ('(' or ')' or '-')));
}
