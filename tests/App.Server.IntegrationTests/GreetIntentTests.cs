using App.Client.Intents;
using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;
using App.Contracts;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Server.IntegrationTests;

/// <summary>Performs client intents against the real server, with no view model involved.</summary>
public class GreetIntentTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private GrpcChannel _channel = null!;
    private IntentDispatcher _dispatcher = null!;

    [OneTimeSetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _channel = GrpcChannel.ForAddress(
            _factory.Server.BaseAddress,
            new GrpcChannelOptions { HttpHandler = _factory.Server.CreateHandler() });
        var gateway = new GrpcGreetingGateway(new Greeter.GreeterClient(_channel));
        _dispatcher = new IntentDispatcher([new GreetIntentHandler(gateway)]);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _channel.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task PerformAsync_GreetIntent_ReturnsServerGreeting()
    {
        var result = await _dispatcher.PerformAsync(new GreetIntent(" Ada "));

        Assert.That(result, Is.EqualTo("Hello, Ada!"));
    }

    [Test]
    public void PerformAsync_BlankName_ThrowsIntentFailedWithServerMessage()
    {
        var exception = Assert.ThrowsAsync<IntentFailedException>(
            async () => await _dispatcher.PerformAsync(new GreetIntent(" ")));

        Assert.That(exception!.Message, Is.EqualTo("Name must not be blank."));
    }
}
