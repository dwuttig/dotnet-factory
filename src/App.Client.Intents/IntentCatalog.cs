namespace App.Client.Intents;

/// <summary>Lists every registered intent with its metadata, so actions can be found without the UI.</summary>
public sealed class IntentCatalog(IEnumerable<IIntentHandler> handlers)
{
    public IReadOnlyList<IntentDescriptor> Intents { get; } = handlers
        .Select(handler => IntentDescriptor.For(handler.IntentType))
        .OrderBy(descriptor => descriptor.Name, StringComparer.Ordinal)
        .ToArray();
}
