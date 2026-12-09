namespace App.Client.Intents;

/// <summary>Untyped view of a handler, used by the dispatcher and the catalog.</summary>
public interface IIntentHandler
{
    Type IntentType { get; }

    Task<object?> PerformAsync(object intent, CancellationToken cancellationToken);
}
