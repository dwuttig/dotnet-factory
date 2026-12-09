namespace App.Client.Intents.Tests;

internal static class IntentTypes
{
    /// <summary>Every concrete intent type in the production assembly.</summary>
    public static IEnumerable<Type> All() =>
        typeof(IIntent<>).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.GetInterfaces()
                .Any(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IIntent<>)));
}
