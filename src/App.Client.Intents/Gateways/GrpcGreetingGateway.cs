using App.Contracts;
using Grpc.Core;

namespace App.Client.Intents.Gateways;

public sealed class GrpcGreetingGateway(Greeter.GreeterClient client) : IGreetingGateway
{
    public async Task<string> GreetAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var reply = await client.GreetAsync(
                new GreetRequest { Name = name },
                deadline: DateTime.UtcNow.AddSeconds(10),
                cancellationToken: cancellationToken);
            return reply.Message;
        }
        catch (RpcException exception)
        {
            throw new GatewayException(exception.Status.Detail, exception);
        }
    }
}
