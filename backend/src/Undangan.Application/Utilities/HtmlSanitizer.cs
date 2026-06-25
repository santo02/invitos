using System.Text.RegularExpressions;

namespace Undangan.Application.Utilities;

public static class HtmlSanitizer
{
    /// <summary>
    /// Strips all HTML tags from input to prevent XSS
    /// </summary>
    public static string Sanitize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove HTML tags
        var result = Regex.Replace(input, @"<[^>]*>", string.Empty, RegexOptions.IgnoreCase);
        // Remove HTML entities
        result = Regex.Replace(result, @"&[a-zA-Z]+;", string.Empty);
        // Remove script/event handler content
        result = Regex.Replace(result, @"javascript:", string.Empty, RegexOptions.IgnoreCase);
        // Trim whitespace
        return result.Trim();
    }
}
