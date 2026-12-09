namespace App.Client.Intents.Amounts;

[Intent("List languages", Description = "Lists the languages the server can write amounts in.")]
public sealed record ListLanguagesIntent : IIntent<IReadOnlyList<LanguageOption>>;
