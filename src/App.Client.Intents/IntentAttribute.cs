namespace App.Client.Intents;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class IntentAttribute(string title) : Attribute
{
    public string Title { get; } = title;

    public string Description { get; init; } = string.Empty;
}
