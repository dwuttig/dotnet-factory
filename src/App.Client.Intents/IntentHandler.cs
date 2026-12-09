namespace App.Client.Intents;

/// <summary>Performs exactly one intent type.</summary>
public abstract class IntentHandler<TIntent, TResult> : IIntentHandler
    where TIntent : IIntent<TResult>
{
    public Type IntentType => typeof(TIntent);

    public abstract Task<TResult> PerformAsync(TIntent intent, CancellationToken cancellationToken);

    async Task<object?> IIntentHandler.PerformAsync(object intent, CancellationToken cancellationToken) =>
        await PerformAsync((TIntent)intent, cancellationToken);
}
