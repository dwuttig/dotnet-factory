using System.Text.RegularExpressions;

namespace App.Server.Application;

/// <summary>Writes a money amount in words; the currency follows the language.</summary>
public sealed partial class AmountInWordsConverter
{
    public IReadOnlyList<(string Code, string DisplayName)> Languages { get; } = [("en", "English"), ("de", "German")];

    /// <exception cref="ArgumentException">The amount or the language code is invalid.</exception>
    public string Convert(string amount, string languageCode)
    {
        var match = AmountPattern().Match((amount ?? string.Empty).Trim());
        if (!match.Success)
        {
            throw new ArgumentException(
                "Amount must be a number from 0 to 999999999.99 with at most two decimals.");
        }

        var units = int.Parse(match.Groups["units"].Value, System.Globalization.CultureInfo.InvariantCulture);
        var cents = match.Groups["cents"].Success
            ? int.Parse(match.Groups["cents"].Value.PadRight(2, '0'), System.Globalization.CultureInfo.InvariantCulture)
            : 0;

        return languageCode switch
        {
            "en" => English(units, cents),
            "de" => German(units, cents),
            _ => throw new ArgumentException($"Unknown language '{languageCode}'."),
        };
    }

    [GeneratedRegex(@"^(?<units>[0-9]{1,9})(?:[.,](?<cents>[0-9]{1,2}))?\z")]
    private static partial Regex AmountPattern();

    private static readonly string[] EnglishSmall =
    [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen",
    ];

    private static readonly string[] EnglishTens =
        ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];

    private static string English(int units, int cents)
    {
        var text = $"{EnglishNumber(units)} {(units == 1 ? "dollar" : "dollars")}";
        return cents == 0 ? text : $"{text} and {EnglishNumber(cents)} {(cents == 1 ? "cent" : "cents")}";
    }

    private static string EnglishNumber(int n)
    {
        if (n == 0)
        {
            return "zero";
        }

        var parts = new List<string>();
        foreach (var (size, name) in new[] { (1_000_000, " million"), (1_000, " thousand"), (1, "") })
        {
            var group = n / size % 1000;
            if (group > 0)
            {
                parts.Add(EnglishBelowThousand(group) + name);
            }
        }

        return string.Join(" ", parts);
    }

    private static string EnglishBelowThousand(int n)
    {
        var hundreds = n / 100;
        var rest = n % 100;
        var parts = new List<string>();
        if (hundreds > 0)
        {
            parts.Add($"{EnglishSmall[hundreds]} hundred");
        }

        if (rest is > 0 and < 20)
        {
            parts.Add(EnglishSmall[rest]);
        }
        else if (rest >= 20)
        {
            parts.Add(rest % 10 == 0 ? EnglishTens[rest / 10] : $"{EnglishTens[rest / 10]}-{EnglishSmall[rest % 10]}");
        }

        return string.Join(" ", parts);
    }

    private static readonly string[] GermanSmall =
    [
        "null", "eins", "zwei", "drei", "vier", "fünf", "sechs", "sieben", "acht", "neun", "zehn",
        "elf", "zwölf", "dreizehn", "vierzehn", "fünfzehn", "sechzehn", "siebzehn", "achtzehn", "neunzehn",
    ];

    private static readonly string[] GermanTens =
        ["", "", "zwanzig", "dreißig", "vierzig", "fünfzig", "sechzig", "siebzig", "achtzig", "neunzig"];

    private static string German(int units, int cents)
    {
        var text = $"{GermanCount(units)} Euro";
        return cents == 0 ? text : $"{text} und {GermanCount(cents)} Cent";
    }

    // Before a noun, a lone 1 is "ein" ("ein Euro"), elsewhere a final 1 is "eins" ("einhunderteins").
    private static string GermanCount(int n) => n == 1 ? "ein" : GermanNumber(n);

    private static string GermanNumber(int n)
    {
        if (n == 0)
        {
            return "null";
        }

        var millions = n / 1_000_000;
        var thousands = n / 1000 % 1000;
        var rest = n % 1000;
        var parts = new List<string>();
        if (millions > 0)
        {
            // Million is feminine: "eine Million", "einhunderteine Millionen".
            var count = GermanBelowThousand(millions, final: false);
            parts.Add(millions == 1 ? "eine Million" : $"{(count.EndsWith("ein", StringComparison.Ordinal) ? count + "e" : count)} Millionen");
        }

        var below = (thousands > 0 ? GermanBelowThousand(thousands, final: false) + "tausend" : string.Empty)
            + (rest > 0 ? GermanBelowThousand(rest, final: true) : string.Empty);
        if (below.Length > 0)
        {
            parts.Add(below);
        }

        return string.Join(" ", parts);
    }

    private static string GermanBelowThousand(int n, bool final)
    {
        var hundreds = n / 100;
        var rest = n % 100;
        var text = hundreds > 0 ? (hundreds == 1 ? "ein" : GermanSmall[hundreds]) + "hundert" : string.Empty;
        if (rest == 1)
        {
            return text + (final ? "eins" : "ein");
        }

        if (rest is > 0 and < 20)
        {
            return text + GermanSmall[rest];
        }

        if (rest >= 20)
        {
            var ones = rest % 10;
            var onesText = ones == 1 ? "ein" : GermanSmall[ones];
            return text + (ones == 0 ? GermanTens[rest / 10] : $"{onesText}und{GermanTens[rest / 10]}");
        }

        return text;
    }
}
