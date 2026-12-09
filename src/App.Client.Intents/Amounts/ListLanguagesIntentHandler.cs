using App.Client.Intents.Gateways;

namespace App.Client.Intents.Amounts;

public sealed class ListLanguagesIntentHandler(IAmountInWordsGateway gateway)
    : IntentHandler<ListLanguagesIntent, IReadOnlyList<LanguageOption>>
{
    public override Task<IReadOnlyList<LanguageOption>> PerformAsync(ListLanguagesIntent intent, CancellationToken cancellationToken) =>
        gateway.ListLanguagesAsync(cancellationToken);
}
