namespace App.Client.Cli;

public static class ServerAddress
{
    public const string Default = "https://localhost:7100";

    public const string EnvironmentVariable = "APP_SERVER_URL";

    /// <summary>The option wins over the environment, which wins over the default.</summary>
    public static string Resolve(string? option, string? environment) =>
        !string.IsNullOrWhiteSpace(option) ? option
        : !string.IsNullOrWhiteSpace(environment) ? environment
        : Default;
}
