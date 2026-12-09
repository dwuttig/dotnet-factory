using App.Client.Intents.Gateways;

namespace App.Client.Intents.Greeting;

public sealed class GreetIntentHandler(IGreetingGateway gateway) : IntentHandler<GreetIntent, string>
{
    public override Task<string> PerformAsync(GreetIntent intent, CancellationToken cancellationToken) =>
        gateway.GreetAsync(intent.Name, cancellationToken);
}
