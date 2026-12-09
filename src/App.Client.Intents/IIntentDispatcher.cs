namespace App.Client.Intents;

public interface IIntentDispatcher
{
    /// <summary>Performs the intent through its registered handler.</summary>
    /// <exception cref="IntentFailedException">An expected failure, such as an unreachable server.</exception>
    /// <exception cref="InvalidOperationException">No handler is registered for the intent type.</exception>
    Task<TResult> PerformAsync<TResult>(IIntent<TResult> intent, CancellationToken cancellationToken = default);
}
