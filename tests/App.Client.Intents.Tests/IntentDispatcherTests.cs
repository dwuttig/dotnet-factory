using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;

namespace App.Client.Intents.Tests;

public class IntentDispatcherTests
{
    [Test]
    public async Task PerformAsync_GreetIntent_ReturnsHandlerResult()
    {
        var dispatcher = new IntentDispatcher([new GreetIntentHandler(new FakeGreetingGateway(name => $"Hello, {name}!"))]);

        var result = await dispatcher.PerformAsync(new GreetIntent("Ada"));

        Assert.That(result, Is.EqualTo("Hello, Ada!"));
    }

    [Test]
    public void PerformAsync_NoHandler_ThrowsNamingIntentType()
    {
        var dispatcher = new IntentDispatcher([]);

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await dispatcher.PerformAsync(new GreetIntent("Ada")));

        Assert.That(exception!.Message, Does.Contain(typeof(GreetIntent).FullName));
    }

    [Test]
    public void PerformAsync_GatewayFails_ThrowsIntentFailedWithGatewayMessage()
    {
        var dispatcher = new IntentDispatcher(
            [new GreetIntentHandler(new FakeGreetingGateway(_ => throw new GatewayException("offline")))]);

        var exception = Assert.ThrowsAsync<IntentFailedException>(
            async () => await dispatcher.PerformAsync(new GreetIntent("Ada")));

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Message, Is.EqualTo("offline"));
            Assert.That(exception.InnerException, Is.TypeOf<GatewayException>());
        });
    }

    [Test]
    public void Constructor_TwoHandlersForOneIntent_Throws()
    {
        var gateway = new FakeGreetingGateway(name => name);

        Assert.That(
            () => new IntentDispatcher([new GreetIntentHandler(gateway), new GreetIntentHandler(gateway)]),
            Throws.ArgumentException);
    }
}
