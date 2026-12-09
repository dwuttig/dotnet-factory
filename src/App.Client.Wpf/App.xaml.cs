using System.Windows;
using App.Client.Core;
using App.Client.Intents;
using App.Client.Intents.Amounts;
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
        var viewModel = Container.Resolve<MainViewModel>();
        window.DataContext = viewModel;
        // Failures are shown by the view model itself.
        _ = viewModel.LoadLanguagesAsync();
        return window;
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        var channel = GrpcChannel.ForAddress("https://localhost:7100");
        containerRegistry.RegisterInstance(new Greeter.GreeterClient(channel));
        containerRegistry.RegisterSingleton<IGreetingGateway, GrpcGreetingGateway>();
        containerRegistry.RegisterInstance(new AmountInWords.AmountInWordsClient(channel));
        containerRegistry.RegisterSingleton<IAmountInWordsGateway, GrpcAmountInWordsGateway>();

        // Every intent handler is listed here; the dispatcher and the catalog share this list.
        containerRegistry.RegisterSingleton<GreetIntentHandler>();
        containerRegistry.RegisterSingleton<ListLanguagesIntentHandler>();
        containerRegistry.RegisterSingleton<ConvertAmountIntentHandler>();
        containerRegistry.RegisterSingleton<IIntentDispatcher>(container => new IntentDispatcher(IntentHandlers(container)));
        containerRegistry.RegisterSingleton<IntentCatalog>(container => new IntentCatalog(IntentHandlers(container)));
    }

    private static IIntentHandler[] IntentHandlers(IContainerProvider container) =>
    [
        container.Resolve<GreetIntentHandler>(),
        container.Resolve<ListLanguagesIntentHandler>(),
        container.Resolve<ConvertAmountIntentHandler>(),
    ];
}
