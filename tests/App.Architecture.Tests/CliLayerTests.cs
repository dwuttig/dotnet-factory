using System.Reflection;

namespace App.Architecture.Tests;

/// <summary>The CLI is a second client host: it must not depend on WPF, Prism or view models (ADR 0003).</summary>
public class CliLayerTests
{
    private static readonly string[] Forbidden =
        ["PresentationFramework", "PresentationCore", "WindowsBase", "Prism", "Unity", "App.Client.Core", "App.Client.Wpf"];

    [Test]
    public void Cli_DoesNotReferenceWpfPrismOrViewModels()
    {
        var offenders = Assembly.Load("App.Client.Cli")
            .GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => Forbidden.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)));

        Assert.That(offenders, Is.Empty);
    }
}
