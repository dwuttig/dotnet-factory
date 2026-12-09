namespace App.Client.Intents.Amounts;

[Intent("Convert amount", Description = "Asks the server to write a money amount in words in the given language.")]
public sealed record ConvertAmountIntent(
    [property: IntentParameter("Amount", Description = "A non-negative amount with at most two decimals, for example 1,20.")] string Amount,
    [property: IntentParameter("Language", Description = "The code of a language from List languages, for example en.")] string LanguageCode)
    : IIntent<string>;
