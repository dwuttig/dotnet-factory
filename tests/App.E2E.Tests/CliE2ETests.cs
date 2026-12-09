using System.Text.Json;

namespace App.E2E.Tests;

[Category("E2E")]
public class CliE2ETests
{
    [Test]
    public async Task ListLanguages_Server_ReturnsEnAndDe()
    {
        var result = await CliProcess.RunAsync(ServerContainerFixture.ServerUrl, "ListLanguages");

        var codes = JsonDocument.Parse(result.Output).RootElement.EnumerateArray()
            .Select(language => language.GetProperty("Code").GetString());
        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(0), result.Error);
            Assert.That(codes, Is.EqualTo(new[] { "en", "de" }));
        });
    }

    [TestCase("en", "one dollar and twenty cents")]
    [TestCase("de", "ein Euro und zwanzig Cent")]
    public async Task ConvertAmount_EnglishAndGerman_ReturnsWords(string language, string expected)
    {
        var result = await CliProcess.RunAsync(
            ServerContainerFixture.ServerUrl, "ConvertAmount", "--Amount", "1,20", "--LanguageCode", language);

        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(0), result.Error);
            Assert.That(result.Output, Is.EqualTo(expected));
        });
    }

    [Test]
    public async Task ConvertAmount_InvalidAmount_Returns1WithServerMessage()
    {
        var result = await CliProcess.RunAsync(
            ServerContainerFixture.ServerUrl, "ConvertAmount", "--Amount", "abc", "--LanguageCode", "en");

        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(1));
            Assert.That(result.Output, Is.Empty);
            Assert.That(result.Error, Is.EqualTo("Amount must be a number from 0 to 999999999.99 with at most two decimals."));
        });
    }

    [Test]
    public async Task Greet_Name_PrintsGreeting()
    {
        var result = await CliProcess.RunAsync(ServerContainerFixture.ServerUrl, "Greet", "--Name", "Daniel");

        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(0), result.Error);
            Assert.That(result.Output, Is.EqualTo("Hello, Daniel!"));
        });
    }

    [Test]
    public async Task ListLanguages_NoServer_Returns1WithoutStackTrace()
    {
        var result = await CliProcess.RunAsync("http://127.0.0.1:1", "ListLanguages");

        Assert.Multiple(() =>
        {
            Assert.That(result.ExitCode, Is.EqualTo(1));
            Assert.That(result.Error, Is.Not.Empty.And.Not.Contain(" at "));
        });
    }
}
