using App.Server.Application;

namespace App.Server.Application.Tests;

public class GreetingComposerTests
{
    [Test]
    public void Compose_NameWithSpaces_ReturnsTrimmedGreeting() =>
        Assert.That(new GreetingComposer().Compose(" Ada "), Is.EqualTo("Hello, Ada!"));

    [Test]
    public void Compose_BlankName_Throws() =>
        Assert.That(() => new GreetingComposer().Compose(" "), Throws.ArgumentException);
}
