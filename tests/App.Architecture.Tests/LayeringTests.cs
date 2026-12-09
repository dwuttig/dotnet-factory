using System.Reflection;

namespace App.Architecture.Tests;

public class LayeringTests
{
    [TestCase("App.Contracts", new string[0])]
    [TestCase("App.Server.Application", new string[0])]
    [TestCase("App.Server", new[] { "App.Contracts", "App.Server.Application" })]
    [TestCase("App.Client.Intents", new[] { "App.Contracts" })]
    [TestCase("App.Client.Cli", new[] { "App.Contracts", "App.Client.Intents" })]
    [TestCase("App.Client.Core", new[] { "App.Client.Intents" })]
    public void Assembly_ReferencesOnlyAllowedLayers(string assemblyName, string[] allowed)
    {
        var references = Assembly.Load(assemblyName)
            .GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("App.", StringComparison.Ordinal));

        Assert.That(references, Is.SubsetOf(allowed));
    }
}
