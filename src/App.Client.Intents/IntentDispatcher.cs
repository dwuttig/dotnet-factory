using App.Client.Intents.Gateways;

namespace App.Client.Intents;

public sealed class IntentDispatcher : IIntentDispatcher
{
    private readonly Dictionary<Type, IIntentHandler> _handlers = [];

    public IntentDispatcher(IEnumerable<IIntentHandler> handlers)
    {
        foreach (var handler in handlers)
        {
            if (!_handlers.TryAdd(handler.IntentType, handler))
            {
                throw new ArgumentException(
                    $"More than one handler is registered for intent '{handler.IntentType.FullName}'.",
                    nameof(handlers));
            }
        }
    }

    public async Task<TResult> PerformAsync<TResult>(
        IIntent<TResult> intent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(intent);

        if (!_handlers.TryGetValue(intent.GetType(), out var handler))
        {
            throw new InvalidOperationException(
                $"No handler is registered for intent '{intent.GetType().FullName}'.");
        }

        try
        {
            return (TResult)(await handler.PerformAsync(intent, cancellationToken))!;
        }
        catch (GatewayException exception)
        {
            throw new IntentFailedException(exception.Message, exception);
        }
    }
}
