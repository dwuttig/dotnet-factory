namespace App.Client.Intents.Gateways;

public sealed class GatewayException(string message, Exception? inner = null) : Exception(message, inner);
