namespace App.Client.Intents.Gateways;

public interface IGreetingGateway
{
    Task<string> GreetAsync(string name, CancellationToken cancellationToken = default);
}
