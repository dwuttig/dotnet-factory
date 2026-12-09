using App.Client.Intents;
using App.Client.Intents.Amounts;
using App.Client.Intents.Gateways;
using App.Client.Intents.Greeting;

namespace App.Client.Cli.Tests;

public class CliRunnerTests
{
    private sealed class FakeAmountGateway : IAmountInWordsGateway
    {
        public Exception? Failure { get; init; }

        public Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default) =>
            Failure is null
                ? Task.FromResult<IReadOnlyList<LanguageOption>>([new("en", "English"), new("de", "German")])
                : Task.FromException<IReadOnlyList<LanguageOption>>(Failure);

        public Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default) =>
            Failure is null ? Task.FromResult($"{amount}|{languageCode}") : Task.FromException<string>(Failure);
    }

    private sealed class FakeGreetingGateway : IGreetingGateway
    {
        public Task<string> GreetAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult($"Hello, {name}");
    }

    private static async Task<(int Exit, string Out, string Err, string? Server)> RunAsync(
        string[] args, Exception? failure = null, string? environmentServer = null)
    {
        string? server = null;
        var runner = new CliRunner(address =>
        {
            server = address;
            var amounts = new FakeAmountGateway { Failure = failure };
            IIntentHandler[] handlers =
            [
                new GreetIntentHandler(new FakeGreetingGateway()),
                new ListLanguagesIntentHandler(amounts),
                new ConvertAmountIntentHandler(amounts),
            ];
            return (new IntentDispatcher(handlers), new IntentCatalog(handlers));
        }, environmentServer);
        var output = new StringWriter();
        var error = new StringWriter();
        var exit = await runner.RunAsync(args, output, error);
        return (exit, output.ToString(), error.ToString(), server);
    }

    [Test]
    public async Task RunAsync_List_PrintsEveryIntentWithTitleAndDescription()
    {
        var (exit, output, _, _) = await RunAsync(["list"]);

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(0));
            Assert.That(output, Does.Contain("ConvertAmount\tConvert amount\tAsks the server"));
            Assert.That(output, Does.Contain("Greet\tGreet\t"));
            Assert.That(output, Does.Contain("ListLanguages\tList languages\t"));
        });
    }

    [Test]
    public async Task RunAsync_Help_PrintsDescriptionAndRequiredParameters()
    {
        var (exit, output, _, _) = await RunAsync(["ConvertAmount", "--help"]);

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(0));
            Assert.That(output, Does.Contain("Asks the server to write a money amount"));
            Assert.That(output, Does.Contain("--Amount (required)"));
            Assert.That(output, Does.Contain("--LanguageCode (required) The code of a language"));
            Assert.That(output, Does.Contain("--Amount (required) A non-negative amount"));
        });
    }

    [Test]
    public async Task RunAsync_ConvertAmount_PrintsStringResult()
    {
        var (exit, output, error, _) = await RunAsync(["ConvertAmount", "--Amount", "1,20", "--LanguageCode", "en"]);

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(0));
            Assert.That(output, Is.EqualTo($"1,20|en{Environment.NewLine}"));
            Assert.That(error, Is.Empty);
        });
    }

    [Test]
    public async Task RunAsync_ListLanguages_PrintsJson()
    {
        var (exit, output, _, _) = await RunAsync(["ListLanguages"]);

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(0));
            Assert.That(output, Does.Contain("\"Code\": \"en\"").And.Contain("\"DisplayName\": \"German\""));
        });
    }

    [Test]
    public async Task RunAsync_GatewayFails_PrintsMessageToStderrAndReturns1()
    {
        var (exit, output, error, _) = await RunAsync(["ListLanguages"], new GatewayException("server down"));

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(1));
            Assert.That(output, Is.Empty);
            Assert.That(error.Trim(), Is.EqualTo("server down"));
        });
    }

    [TestCase("Nope", "Unknown command")]
    [TestCase("Greet --Nope x", "Unknown parameter")]
    [TestCase("Greet", "Missing required parameter '--Name'")]
    [TestCase("Greet --Name", "needs a value")]
    public async Task RunAsync_UsageProblem_PrintsMessageToStderrAndReturns2(string commandLine, string expected)
    {
        var (exit, output, error, _) = await RunAsync(commandLine.Split(' '));

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(2));
            Assert.That(output, Is.Empty);
            Assert.That(error, Does.Contain(expected));
        });
    }

    [Test]
    public async Task RunAsync_ServerOptionAndEnvironment_OptionWins()
    {
        var (_, _, _, server) = await RunAsync(["list", "--server", "http://a:1"], environmentServer: "http://b:2");

        Assert.That(server, Is.EqualTo("http://a:1"));
    }

    [Test]
    public async Task RunAsync_InvalidServer_Returns2()
    {
        var (exit, _, error, _) = await RunAsync(["list", "--server", "nope"]);

        Assert.Multiple(() =>
        {
            Assert.That(exit, Is.EqualTo(2));
            Assert.That(error, Does.Contain("Invalid server address"));
        });
    }
}
