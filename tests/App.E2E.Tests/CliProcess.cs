using System.Diagnostics;

namespace App.E2E.Tests;

public sealed record CliResult(int ExitCode, string Output, string Error);

public static class CliProcess
{
    /// <summary>Runs the built CLI as a child process, like a user would.</summary>
    public static async Task<CliResult> RunAsync(string server, params string[] args)
    {
        var dll = Path.Combine(AppContext.BaseDirectory, "App.Client.Cli.dll");
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.ArgumentList.Add(dll);
        foreach (var arg in args.Concat(["--server", server]))
        {
            start.ArgumentList.Add(arg);
        }

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        return new CliResult(process.ExitCode, (await output).Trim(), (await error).Trim());
    }
}
