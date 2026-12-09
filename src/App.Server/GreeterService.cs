using App.Contracts;
using App.Server.Application;
using Grpc.Core;

namespace App.Server;

public sealed class GreeterService(GreetingComposer composer) : Greeter.GreeterBase
{
    public override Task<GreetReply> Greet(GreetRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Name must not be blank."));
        }

        return Task.FromResult(new GreetReply { Message = composer.Compose(request.Name) });
    }
}
