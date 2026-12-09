namespace App.Client.Cli.Tests;

public class ServerAddressTests
{
    [Test]
    public void Resolve_OptionAndEnvironment_OptionWins() =>
        Assert.That(ServerAddress.Resolve("http://a", "http://b"), Is.EqualTo("http://a"));

    [Test]
    public void Resolve_OnlyEnvironment_ReturnsEnvironment() =>
        Assert.That(ServerAddress.Resolve(null, "http://b"), Is.EqualTo("http://b"));

    [Test]
    public void Resolve_Nothing_ReturnsDefault() =>
        Assert.That(ServerAddress.Resolve(null, " "), Is.EqualTo(ServerAddress.Default));
}
