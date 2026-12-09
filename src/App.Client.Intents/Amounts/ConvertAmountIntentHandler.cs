using App.Client.Intents.Gateways;

namespace App.Client.Intents.Amounts;

public sealed class ConvertAmountIntentHandler(IAmountInWordsGateway gateway) : IntentHandler<ConvertAmountIntent, string>
{
    public override Task<string> PerformAsync(ConvertAmountIntent intent, CancellationToken cancellationToken) =>
        gateway.ConvertAsync(intent.Amount, intent.LanguageCode, cancellationToken);
}
