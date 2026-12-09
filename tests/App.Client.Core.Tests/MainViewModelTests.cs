using App.Client.Core;
using App.Client.Intents;
using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;

namespace App.Client.Core.Tests;

public class MainViewModelTests
{
    [Test]
    public async Task GreetAsync_Success_ShowsReply()
    {
        var viewModel = new MainViewModel(Dispatcher(name => $"Hello, {name}!")) { Name = "Ada" };

        await viewModel.GreetAsync();

        Assert.That(viewModel.Result, Is.EqualTo("Hello, Ada!"));
    }

    [Test]
    public async Task GreetAsync_Failure_ShowsErrorAndStaysUsable()
    {
        var viewModel = new MainViewModel(Dispatcher(_ => throw new GatewayException("offline")));

        await viewModel.GreetAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.Result, Is.EqualTo("Error: offline"));
            Assert.That(viewModel.GreetCommand.CanExecute(), Is.True);
        });
    }

    [Test]
    public async Task GreetAsync_Always_DispatchesGreetIntentWithName()
    {
        var dispatcher = new RecordingDispatcher();
        var viewModel = new MainViewModel(dispatcher) { Name = "Ada" };

        await viewModel.GreetAsync();

        Assert.That(dispatcher.Performed, Is.EqualTo(new object[] { new GreetIntent("Ada") }));
    }

    private static IntentDispatcher Dispatcher(Func<string, string> reply) =>
        new([new GreetIntentHandler(new FakeGateway(reply))]);

    private sealed class FakeGateway(Func<string, string> reply) : IGreetingGateway
    {
        public Task<string> GreetAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(reply(name));
    }

    private sealed class RecordingDispatcher : IIntentDispatcher
    {
        public List<object> Performed { get; } = [];

        public Task<TResult> PerformAsync<TResult>(IIntent<TResult> intent, CancellationToken cancellationToken = default)
        {
            Performed.Add(intent);
            return Task.FromResult(default(TResult)!);
        }
    }
}
