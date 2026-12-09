using App.Contracts;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Server.IntegrationTests;

public class AmountInWordsServiceTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private GrpcChannel _channel = null!;
    private AmountInWords.AmountInWordsClient _client = null!;

    [OneTimeSetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _channel = GrpcChannel.ForAddress(
            _factory.Server.BaseAddress,
            new GrpcChannelOptions { HttpHandler = _factory.Server.CreateHandler() });
        _client = new AmountInWords.AmountInWordsClient(_channel);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _channel.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task ListLanguages_Always_ReturnsEnglishThenGerman()
    {
        var reply = await _client.ListLanguagesAsync(new ListLanguagesRequest());

        Assert.That(
            reply.Languages.Select(language => (language.Code, language.DisplayName)),
            Is.EqualTo(new[] { ("en", "English"), ("de", "German") }));
    }

    [Test]
    public async Task ConvertAmount_GermanAmount_ReturnsWords()
    {
        var reply = await _client.ConvertAmountAsync(new ConvertAmountRequest { Amount = "1,20", LanguageCode = "de" });

        Assert.That(reply.Text, Is.EqualTo("ein Euro und zwanzig Cent"));
    }

    [Test]
    public void ConvertAmount_InvalidAmount_ReturnsInvalidArgument()
    {
        var exception = Assert.ThrowsAsync<RpcException>(async () =>
            await _client.ConvertAmountAsync(new ConvertAmountRequest { Amount = "1000000000", LanguageCode = "en" }));

        Assert.That(exception!.StatusCode, Is.EqualTo(StatusCode.InvalidArgument));
    }

    [Test]
    public void ConvertAmount_UnknownLanguage_ReturnsInvalidArgument()
    {
        var exception = Assert.ThrowsAsync<RpcException>(async () =>
            await _client.ConvertAmountAsync(new ConvertAmountRequest { Amount = "1", LanguageCode = "fr" }));

        Assert.That(exception!.StatusCode, Is.EqualTo(StatusCode.InvalidArgument));
    }
}
