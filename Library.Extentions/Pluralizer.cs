using System.Text.RegularExpressions;

namespace Library.Extensions;

public static class Pluralizer
{
    private static readonly HashSet<string> Uncountables = new(StringComparer.OrdinalIgnoreCase)
    {
        "sheep", "fish", "deer", "species", "aircraft", "equipment", "information"
    };

    private static readonly Dictionary<string, string> Irregular = new(StringComparer.OrdinalIgnoreCase)
    {
        { "person", "people" },
        { "man", "men" },
        { "woman", "women" },
        { "child", "children" },
        { "tooth", "teeth" },
        { "foot", "feet" },
        { "mouse", "mice" },
        { "goose", "geese" },
        { "ox", "oxen" }
    };

    private static readonly HashSet<string> OEs = new(StringComparer.OrdinalIgnoreCase)
    {
        "potato", "tomato", "hero", "echo", "veto"
    };

    public static string ToPlural(this string word)
    {
        if (string.IsNullOrWhiteSpace(word))
            return word;

        // Uncountable -> stays the same
        if (Uncountables.Contains(word))
            return word;

        // Irregular words
        if (Irregular.TryGetValue(word, out var irregular))
            return irregular;

        // Ends with "y" and before it is NOT a vowel → ies
        if (Regex.IsMatch(word, @"[^aeiou]y$", RegexOptions.IgnoreCase))
            return Regex.Replace(word, "y$", "ies", RegexOptions.IgnoreCase);

        // Ends with "s", "x", "z", "ch", "sh" → add "es"
        if (Regex.IsMatch(word, @"(s|x|z|ch|sh)$", RegexOptions.IgnoreCase))
            return word + "es";

        // Words ending in "f" or "fe" → replace with "ves"
        if (Regex.IsMatch(word, "(?:[^f]|ff)f$", RegexOptions.IgnoreCase))
            return Regex.Replace(word, "f$", "ves", RegexOptions.IgnoreCase);

        if (Regex.IsMatch(word, "fe$", RegexOptions.IgnoreCase))
            return Regex.Replace(word, "fe$", "ves", RegexOptions.IgnoreCase);

        // Words ending in "o" where plural requires "es"
        if (OEs.Contains(word))
            return word + "es";

        // Default rule → add "s"
        return word + "s";
    }
}
