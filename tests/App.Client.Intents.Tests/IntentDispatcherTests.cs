using App.Client.Intents.Gateways;
using App.Client.Intents.Amounts;

namespace App.Client.Intents.Tests;

public class IntentDispatcherTests
{
    [Test]
    public async Task PerformAsync_ConvertAmountIntent_ReturnsHandlerResult()
    {
        var dispatcher = new IntentDispatcher([new ConvertAmountIntentHandler(new FakeAmountGateway((amount, language) => $"{amount} in {language}"))]);

        var result = await dispatcher.PerformAsync(new ConvertAmountIntent("1", "en"));

        Assert.That(result, Is.EqualTo("1 in en"));
    }

    [Test]
    public void PerformAsync_NoHandler_ThrowsNamingIntentTypeAndCallsNothing()
    {
        var other = new RecordingHandler();
        var dispatcher = new IntentDispatcher([other]);

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await dispatcher.PerformAsync(new ConvertAmountIntent("1", "en")));

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Message, Does.Contain(typeof(ConvertAmountIntent).FullName));
            Assert.That(other.Calls, Is.Zero);
        });
    }

    [Test]
    public void PerformAsync_GatewayFails_ThrowsIntentFailedWithGatewayMessage()
    {
        var dispatcher = new IntentDispatcher(
            [new ConvertAmountIntentHandler(new FakeAmountGateway((_, _) => throw new GatewayException("offline")))]);

        var exception = Assert.ThrowsAsync<IntentFailedException>(
            async () => await dispatcher.PerformAsync(new ConvertAmountIntent("1", "en")));

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Message, Is.EqualTo("offline"));
            Assert.That(exception.InnerException, Is.TypeOf<GatewayException>());
        });
    }

    [Test]
    public void Constructor_TwoHandlersForOneIntent_Throws()
    {
        var gateway = new FakeAmountGateway((amount, _) => amount);

        Assert.That(
            () => new IntentDispatcher([new ConvertAmountIntentHandler(gateway), new ConvertAmountIntentHandler(gateway)]),
            Throws.ArgumentException);
    }

    private sealed class FakeAmountGateway(Func<string, string, string> convert) : IAmountInWordsGateway
    {
        public Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(convert(amount, languageCode));
    }

    private sealed record OtherIntent : IIntent<string>;

    private sealed class RecordingHandler : IntentHandler<OtherIntent, string>
    {
        public int Calls { get; private set; }

        public override Task<string> PerformAsync(OtherIntent intent, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(string.Empty);
        }
    }
}
