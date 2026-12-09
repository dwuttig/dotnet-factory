using App.Client.Core;

namespace App.Client.Core.Tests;

public class MainViewModelTests
{
    [Test]
    public async Task GreetAsync_Success_ShowsReply()
    {
        var viewModel = new MainViewModel(new FakeGateway(name => $"Hello, {name}!")) { Name = "Ada" };

        await viewModel.GreetAsync();

        Assert.That(viewModel.Result, Is.EqualTo("Hello, Ada!"));
    }

    [Test]
    public async Task GreetAsync_Failure_ShowsErrorAndStaysUsable()
    {
        var viewModel = new MainViewModel(new FakeGateway(_ => throw new GatewayException("offline")));

        await viewModel.GreetAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.Result, Is.EqualTo("Error: offline"));
            Assert.That(viewModel.GreetCommand.CanExecute(), Is.True);
        });
    }

    private sealed class FakeGateway(Func<string, string> reply) : IGreetingGateway
    {
        public Task<string> GreetAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(reply(name));
    }
}
