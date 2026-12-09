namespace App.Client.Intents;

/// <summary>Describes an intent parameter. Non-nullable parameters are required.</summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class IntentParameterAttribute(string title) : Attribute
{
    public string Title { get; } = title;

    public string Description { get; init; } = string.Empty;
}
