using App.Client.Cli;
using App.Client.Intents;
using App.Client.Intents.Amounts;
using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;
using App.Contracts;
using Grpc.Net.Client;

var runner = new CliRunner(CreateSession, Environment.GetEnvironmentVariable(ServerAddress.EnvironmentVariable));
return await runner.RunAsync(args, Console.Out, Console.Error);

static (IIntentDispatcher, IntentCatalog) CreateSession(string address)
{
    var channel = GrpcChannel.ForAddress(address);
    var amounts = new GrpcAmountInWordsGateway(new AmountInWords.AmountInWordsClient(channel));

    // Every intent handler is listed here; the dispatcher and the catalog share this list.
    IIntentHandler[] handlers =
    [
        new GreetIntentHandler(new GrpcGreetingGateway(new Greeter.GreeterClient(channel))),
        new ListLanguagesIntentHandler(amounts),
        new ConvertAmountIntentHandler(amounts),
    ];
    return (new IntentDispatcher(handlers), new IntentCatalog(handlers));
}
