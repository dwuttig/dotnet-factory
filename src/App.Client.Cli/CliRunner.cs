using System.Text.Json;
using App.Client.Intents;

namespace App.Client.Cli;

/// <summary>Runs one command line against the intents of a catalog.</summary>
/// <param name="createSession">Builds the dispatcher and catalog for a server address.</param>
/// <param name="environmentServer">Value of <see cref="ServerAddress.EnvironmentVariable"/>, if set.</param>
public sealed class CliRunner(Func<string, (IIntentDispatcher Dispatcher, IntentCatalog Catalog)> createSession, string? environmentServer)
{
    private const int UsageError = 2;
    private const string ServerOption = "--server";
    private const string HelpOption = "--help";

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public async Task<int> RunAsync(string[] args, TextWriter output, TextWriter error, CancellationToken cancellationToken = default)
    {
        string? server = null;
        var rest = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (!args[i].Equals(ServerOption, StringComparison.Ordinal))
            {
                rest.Add(args[i]);
            }
            else if (i + 1 < args.Length)
            {
                server = args[++i];
            }
            else
            {
                return Usage(error, $"Option {ServerOption} needs a value.");
            }
        }

        var address = ServerAddress.Resolve(server, environmentServer);
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return Usage(error, $"Invalid server address '{address}'.");
        }

        var (dispatcher, catalog) = createSession(address);
        if (rest.Count == 0)
        {
            return Usage(error, "No command. Run 'list' to see the commands.");
        }

        if (rest[0].Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var intent in catalog.Intents)
            {
                output.WriteLine($"{intent.Name}\t{intent.Title}\t{intent.Description}");
            }

            return 0;
        }

        var descriptor = catalog.Intents.FirstOrDefault(intent => intent.Name.Equals(rest[0], StringComparison.OrdinalIgnoreCase));
        if (descriptor is null)
        {
            return Usage(error, $"Unknown command '{rest[0]}'. Run 'list' to see the commands.");
        }

        var arguments = rest.Skip(1).ToArray();
        if (arguments.Contains(HelpOption, StringComparer.Ordinal))
        {
            PrintHelp(descriptor, output);
            return 0;
        }

        if (descriptor.Parameters.FirstOrDefault(parameter => parameter.Type != typeof(string)) is { } unsupported)
        {
            return Usage(error, $"Parameter '{unsupported.Name}' has type {unsupported.Type.Name}; only string is supported.");
        }

        var values = ParseValues(arguments, descriptor, out var problem);
        if (values is null)
        {
            return Usage(error, problem!);
        }

        try
        {
            var intent = CreateIntent(descriptor, values);
            output.WriteLine(Format(await PerformAsync(dispatcher, descriptor, intent, cancellationToken)));
            return 0;
        }
        catch (IntentFailedException exception)
        {
            error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static int Usage(TextWriter error, string message)
    {
        error.WriteLine(message);
        return UsageError;
    }

    private static void PrintHelp(IntentDescriptor descriptor, TextWriter output)
    {
        output.WriteLine($"{descriptor.Name}: {descriptor.Description}");
        foreach (var parameter in descriptor.Parameters)
        {
            output.WriteLine($"  --{parameter.Name} ({(parameter.IsRequired ? "required" : "optional")}) {parameter.Description}");
        }
    }

    private static Dictionary<string, string>? ParseValues(string[] arguments, IntentDescriptor descriptor, out string? problem)
    {
        problem = null;
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < arguments.Length; i += 2)
        {
            var name = arguments[i];
            var parameter = name.StartsWith("--", StringComparison.Ordinal)
                ? descriptor.Parameters.FirstOrDefault(p => p.Name.Equals(name[2..], StringComparison.OrdinalIgnoreCase))
                : null;
            if (parameter is null)
            {
                problem = $"Unknown parameter '{name}' for {descriptor.Name}.";
                return null;
            }

            if (i + 1 >= arguments.Length)
            {
                problem = $"Parameter '{name}' needs a value.";
                return null;
            }

            values[parameter.Name] = arguments[i + 1];
        }

        var missing = descriptor.Parameters.FirstOrDefault(p => p.IsRequired && !values.ContainsKey(p.Name));
        if (missing is not null)
        {
            problem = $"Missing required parameter '--{missing.Name}' for {descriptor.Name}.";
            return null;
        }

        return values;
    }

    private static object CreateIntent(IntentDescriptor descriptor, Dictionary<string, string> values)
    {
        var constructor = descriptor.IntentType.GetConstructors().Single();
        var arguments = constructor.GetParameters()
            .Select(parameter => values.GetValueOrDefault(
                descriptor.Parameters.Single(p => p.Name.Equals(parameter.Name, StringComparison.OrdinalIgnoreCase)).Name))
            .ToArray<object?>();
        return constructor.Invoke(arguments);
    }

    private static async Task<object?> PerformAsync(
        IIntentDispatcher dispatcher, IntentDescriptor descriptor, object intent, CancellationToken cancellationToken)
    {
        var method = typeof(IIntentDispatcher).GetMethod(nameof(IIntentDispatcher.PerformAsync))!
            .MakeGenericMethod(descriptor.ResultType);
        var task = (Task)method.Invoke(dispatcher, [intent, cancellationToken])!;
        await task;
        return task.GetType().GetProperty(nameof(Task<>.Result))!.GetValue(task);
    }

    private static string Format(object? result) =>
        result as string ?? JsonSerializer.Serialize(result, Json);
}
