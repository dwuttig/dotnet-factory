using App.Contracts;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Server.IntegrationTests;

public class GreeterServiceTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private GrpcChannel _channel = null!;
    private Greeter.GreeterClient _client = null!;

    [OneTimeSetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _channel = GrpcChannel.ForAddress(
            _factory.Server.BaseAddress,
            new GrpcChannelOptions { HttpHandler = _factory.Server.CreateHandler() });
        _client = new Greeter.GreeterClient(_channel);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _channel.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task Greet_ValidName_ReturnsGreeting()
    {
        var reply = await _client.GreetAsync(new GreetRequest { Name = "Ada" });

        Assert.That(reply.Message, Is.EqualTo("Hello, Ada!"));
    }

    [Test]
    public void Greet_BlankName_ReturnsInvalidArgument()
    {
        var exception = Assert.ThrowsAsync<RpcException>(
            async () => await _client.GreetAsync(new GreetRequest()));

        Assert.That(exception!.StatusCode, Is.EqualTo(StatusCode.InvalidArgument));
    }
}
