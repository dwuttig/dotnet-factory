using App.Client.Intents;
using App.Client.Intents.Amounts;
using App.Client.Intents.Gateways;
using App.Contracts;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Server.IntegrationTests;

/// <summary>Performs the amount intents against the real server, with no view model involved.</summary>
public class AmountIntentTests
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
        var gateway = new GrpcAmountInWordsGateway(new AmountInWords.AmountInWordsClient(_channel));
        _dispatcher = new IntentDispatcher([new ListLanguagesIntentHandler(gateway), new ConvertAmountIntentHandler(gateway)]);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _channel.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task PerformAsync_ListLanguages_ReturnsServerLanguages()
    {
        var languages = await _dispatcher.PerformAsync(new ListLanguagesIntent());

        Assert.That(languages, Is.EqualTo(new[] { new LanguageOption("en", "English"), new LanguageOption("de", "German") }));
    }

    [Test]
    public async Task PerformAsync_ConvertEnglish_ReturnsServerText()
    {
        var text = await _dispatcher.PerformAsync(new ConvertAmountIntent("1,20", "en"));

        Assert.That(text, Is.EqualTo("one dollar and twenty cents"));
    }

    [Test]
    public void PerformAsync_InvalidAmount_ThrowsIntentFailedWithServerMessage()
    {
        var exception = Assert.ThrowsAsync<IntentFailedException>(
            async () => await _dispatcher.PerformAsync(new ConvertAmountIntent("abc", "en")));

        Assert.That(exception!.Message, Is.EqualTo("Amount must be a number from 0 to 999999999.99 with at most two decimals."));
    }
}
