namespace App.Client.Intents.Tests;

public class IntentHandlerCoverageTests
{
    [TestCaseSource(typeof(IntentTypes), nameof(IntentTypes.All))]
    public void EveryIntent_HasExactlyOneHandler(Type intentType)
    {
        var handlers = typeof(IIntent<>).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(IIntentHandler).IsAssignableFrom(type))
            .Where(type => HandledIntent(type) == intentType);

        Assert.That(handlers.Count(), Is.EqualTo(1));
    }

    private static Type? HandledIntent(Type handlerType)
    {
        for (var type = handlerType; type is not null; type = type.BaseType)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IntentHandler<,>))
            {
                return type.GetGenericArguments()[0];
            }
        }

        return null;
    }
}
