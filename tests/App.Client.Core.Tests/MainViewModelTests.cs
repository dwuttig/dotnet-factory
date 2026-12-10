using App.Client.Core;
using App.Client.Intents;
using App.Client.Intents.Amounts;
using App.Client.Intents.Gateways;

namespace App.Client.Core.Tests;

public class MainViewModelTests
{
    [Test]
    public async Task LoadLanguagesAsync_Success_ListsLanguagesAndSelectsFirst()
    {
        var viewModel = new MainViewModel(AmountDispatcher((_, _) => string.Empty));

        await viewModel.LoadLanguagesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.Languages, Is.EqualTo(Languages));
            Assert.That(viewModel.SelectedLanguage, Is.EqualTo(Languages[0]));
            Assert.That(viewModel.ConvertCommand.CanExecute(), Is.True);
        });
    }

    [Test]
    public async Task LoadLanguagesAsync_Failure_ShowsErrorAndStaysUsable()
    {
        var viewModel = new MainViewModel(AmountDispatcher((_, _) => string.Empty, languagesFail: true));

        await viewModel.LoadLanguagesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.AmountInWords, Is.EqualTo("Error: offline"));
            Assert.That(viewModel.ConvertCommand.CanExecute(), Is.True);
        });
    }

    [Test]
    public async Task ConvertAsync_LanguagesNotLoaded_LoadsThemAndConverts()
    {
        var viewModel = new MainViewModel(AmountDispatcher((amount, language) => $"{amount} in {language}")) { Amount = "1" };

        await viewModel.ConvertAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.SelectedLanguage, Is.EqualTo(Languages[0]));
            Assert.That(viewModel.AmountInWords, Is.EqualTo("1 in en"));
        });
    }

    [Test]
    public async Task ConvertAsync_Success_ShowsTextForAmountAndSelectedLanguage()
    {
        var viewModel = new MainViewModel(AmountDispatcher((amount, language) => $"{amount} in {language}"));
        await viewModel.LoadLanguagesAsync();
        viewModel.Amount = "1,20";
        viewModel.SelectedLanguage = Languages[1];

        await viewModel.ConvertAsync();

        Assert.That(viewModel.AmountInWords, Is.EqualTo("1,20 in de"));
    }

    [Test]
    public async Task ConvertAsync_Failure_ShowsErrorAndStaysUsable()
    {
        var viewModel = new MainViewModel(AmountDispatcher((_, _) => throw new GatewayException("Amount is invalid.")));
        await viewModel.LoadLanguagesAsync();

        await viewModel.ConvertAsync();

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.AmountInWords, Is.EqualTo("Error: Amount is invalid."));
            Assert.That(viewModel.ConvertCommand.CanExecute(), Is.True);
        });
    }

    private static readonly LanguageOption[] Languages = [new("en", "English"), new("de", "German")];

    private static IntentDispatcher AmountDispatcher(Func<string, string, string> convert, bool languagesFail = false)
    {
        var gateway = new FakeAmountGateway(convert, languagesFail);
        return new([new ListLanguagesIntentHandler(gateway), new ConvertAmountIntentHandler(gateway)]);
    }

    private sealed class FakeAmountGateway(Func<string, string, string> convert, bool languagesFail) : IAmountInWordsGateway
    {
        public Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default) =>
            languagesFail
                ? throw new GatewayException("offline")
                : Task.FromResult<IReadOnlyList<LanguageOption>>(Languages);

        public Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(convert(amount, languageCode));
    }
}
