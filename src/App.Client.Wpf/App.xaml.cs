using System.Windows;
using App.Client.Core;
using App.Client.Intents;
using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;
using App.Contracts;
using Grpc.Net.Client;
using Prism.Ioc;

namespace App.Client.Wpf;

public partial class ClientApplication
{
    protected override Window CreateShell()
    {
        var window = Container.Resolve<MainWindow>();
        window.DataContext = Container.Resolve<MainViewModel>();
        return window;
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        var channel = GrpcChannel.ForAddress("https://localhost:7100");
        containerRegistry.RegisterInstance(new Greeter.GreeterClient(channel));
        containerRegistry.RegisterSingleton<IGreetingGateway, GrpcGreetingGateway>();

        // Every intent handler is listed here; the dispatcher and the catalog share this list.
        containerRegistry.RegisterSingleton<GreetIntentHandler>();
        containerRegistry.RegisterSingleton<IIntentDispatcher>(container => new IntentDispatcher(IntentHandlers(container)));
        containerRegistry.RegisterSingleton<IntentCatalog>(container => new IntentCatalog(IntentHandlers(container)));
    }

    private static IIntentHandler[] IntentHandlers(IContainerProvider container) =>
    [
        container.Resolve<GreetIntentHandler>(),
    ];
}
