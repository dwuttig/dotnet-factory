namespace App.Client.Intents.Greeting;

[Intent("Greet", Description = "Asks the server to greet a person by name.")]
public sealed record GreetIntent(
    [property: IntentParameter("Name", Description = "The name of the person to greet.")] string Name)
    : IIntent<string>;
