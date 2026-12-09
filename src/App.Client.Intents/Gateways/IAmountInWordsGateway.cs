using App.Client.Intents.Amounts;

namespace App.Client.Intents.Gateways;

public interface IAmountInWordsGateway
{
    Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default);

    Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default);
}
