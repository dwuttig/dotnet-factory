using App.Client.Intents.Amounts;
using App.Client.Intents.Gateways;

namespace App.Client.Intents.Tests;

public class IntentCatalogTests
{
    [Test]
    public void Intents_AmountIntentsRegistered_DescribesConvertAmountAndListLanguages()
    {
        var gateway = new NoAmountGateway();
        var catalog = new IntentCatalog([new ListLanguagesIntentHandler(gateway), new ConvertAmountIntentHandler(gateway)]);

        var convert = catalog.Intents.Single(intent => intent.Name == "ConvertAmount");
        var list = catalog.Intents.Single(intent => intent.Name == "ListLanguages");

        Assert.Multiple(() =>
        {
            Assert.That(convert.Title, Is.EqualTo("Convert amount"));
            Assert.That(convert.ResultType, Is.EqualTo(typeof(string)));
            Assert.That(
                convert.Parameters.Select(parameter => (parameter.Name, parameter.Title, parameter.Type, parameter.IsRequired)),
                Is.EqualTo(new[]
                {
                    (nameof(ConvertAmountIntent.Amount), "Amount", typeof(string), true),
                    (nameof(ConvertAmountIntent.LanguageCode), "Language", typeof(string), true),
                }));
            Assert.That(list.Title, Is.EqualTo("List languages"));
            Assert.That(list.Description, Is.Not.Empty);
            Assert.That(list.ResultType, Is.EqualTo(typeof(IReadOnlyList<LanguageOption>)));
            Assert.That(list.Parameters, Is.Empty);
        });
    }

    private sealed class NoAmountGateway : IAmountInWordsGateway
    {
        public Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
