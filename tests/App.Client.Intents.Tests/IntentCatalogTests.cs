using App.Client.Intents.Greeting;

namespace App.Client.Intents.Tests;

public class IntentCatalogTests
{
    [Test]
    public void Intents_GreetRegistered_DescribesGreetAndItsNameParameter()
    {
        var catalog = new IntentCatalog([new GreetIntentHandler(new FakeGreetingGateway(name => name))]);

        var greet = catalog.Intents.Single();
        var name = greet.Parameters.Single();

        Assert.Multiple(() =>
        {
            Assert.That(greet.Name, Is.EqualTo("Greet"));
            Assert.That(greet.Title, Is.EqualTo("Greet"));
            Assert.That(greet.Description, Is.Not.Empty);
            Assert.That(greet.ResultType, Is.EqualTo(typeof(string)));
            Assert.That(name.Name, Is.EqualTo(nameof(GreetIntent.Name)));
            Assert.That(name.Title, Is.EqualTo("Name"));
            Assert.That(name.Description, Is.Not.Empty);
            Assert.That(name.Type, Is.EqualTo(typeof(string)));
            Assert.That(name.IsRequired, Is.True);
        });
    }
}
