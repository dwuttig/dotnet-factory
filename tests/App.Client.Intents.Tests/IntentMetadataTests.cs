using System.Diagnostics.CodeAnalysis;

namespace App.Client.Intents.Tests;

public class IntentMetadataTests
{
    private static IEnumerable<Type> AllIntentTypes() =>
        typeof(IIntent<>).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.GetInterfaces()
                .Any(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IIntent<>)));

    [Test]
    public void AllIntentTypes_AreFound() => Assert.That(AllIntentTypes(), Is.Not.Empty);

    [TestCaseSource(nameof(AllIntentTypes))]
    public void For_EveryIntentInApp_HasCompleteMetadata(Type intentType) =>
        Assert.That(() => IntentDescriptor.For(intentType), Throws.Nothing);

    [Test]
    public void For_IntentWithoutMetadata_ThrowsNamingTheGaps()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => IntentDescriptor.For(typeof(UndescribedIntent)));

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Message, Does.Contain("[Intent]"));
            Assert.That(exception.Message, Does.Contain(nameof(UndescribedIntent.Value)));
        });
    }

    [Test]
    public void For_NullableParameter_IsOptional() =>
        Assert.That(IntentDescriptor.For(typeof(OptionalIntent)).Parameters.Single().IsRequired, Is.False);

    [SuppressMessage("Performance", "CA1812", Justification = "Only inspected by reflection.")]
    private sealed record UndescribedIntent(string Value) : IIntent<string>;

    [Intent("Optional", Description = "Has an optional parameter.")]
    private sealed record OptionalIntent(
        [property: IntentParameter("Note", Description = "An optional note.")] string? Note) : IIntent<string>;
}
