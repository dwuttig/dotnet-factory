namespace App.Client.Core;

public sealed class GatewayException(string message, Exception? inner = null) : Exception(message, inner);
