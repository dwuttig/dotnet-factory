namespace App.Client.Intents;

/// <summary>
/// An action the app can perform, with typed parameters and a typed result.
/// Describe it with <see cref="IntentAttribute"/> and <see cref="IntentParameterAttribute"/>.
/// </summary>
public interface IIntent<TResult>;
