namespace App.Client.Intents;

public sealed record IntentParameterDescriptor(
    string Name,
    string Title,
    string Description,
    Type Type,
    bool IsRequired);
