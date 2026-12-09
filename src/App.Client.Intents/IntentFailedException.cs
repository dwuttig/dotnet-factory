namespace App.Client.Intents;

/// <summary>An expected failure while performing an intent. The message is shown to the user.</summary>
public sealed class IntentFailedException(string message, Exception? inner = null) : Exception(message, inner);
