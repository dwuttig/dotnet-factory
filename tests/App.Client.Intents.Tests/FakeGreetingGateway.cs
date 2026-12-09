using App.Client.Intents.Gateways;

namespace App.Client.Intents.Tests;

internal sealed class FakeGreetingGateway(Func<string, string> reply) : IGreetingGateway
{
    public Task<string> GreetAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(reply(name));
}
