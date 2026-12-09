namespace App.Client.Core;

public interface IGreetingGateway
{
    Task<string> GreetAsync(string name, CancellationToken cancellationToken = default);
}
