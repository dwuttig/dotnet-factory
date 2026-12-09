namespace App.Server.Application;

public sealed class GreetingComposer
{
    public string Compose(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return $"Hello, {name.Trim()}!";
    }
}
