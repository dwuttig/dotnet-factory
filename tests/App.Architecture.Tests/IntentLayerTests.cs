using System.Reflection;

namespace App.Architecture.Tests;

/// <summary>View models reach the server only through intents (ADR 0002).</summary>
public class IntentLayerTests
{
    private const string GatewayNamespace = "App.Client.Intents.Gateways";

    private const BindingFlags Members =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Test]
    public void ClientCore_UsesNoGatewayType()
    {
        var offenders = Assembly.Load("App.Client.Core").GetTypes()
            .SelectMany(type => UsedTypes(type).Select(used => (Owner: type, Used: used)))
            .Where(pair => pair.Used.Namespace == GatewayNamespace)
            .Select(pair => $"{pair.Owner.FullName} uses {pair.Used.FullName}")
            .Distinct();

        Assert.That(offenders, Is.Empty);
    }

    private static IEnumerable<Type> UsedTypes(Type type)
    {
        var direct = type.GetFields(Members).Select(field => field.FieldType)
            .Concat(type.GetProperties(Members).Select(property => property.PropertyType))
            .Concat(type.GetConstructors(Members).SelectMany(Parameters))
            .Concat(type.GetMethods(Members).SelectMany(method => Parameters(method).Append(method.ReturnType)));
        return direct.SelectMany(Expand);
    }

    private static IEnumerable<Type> Parameters(MethodBase method) =>
        method.GetParameters().Select(parameter => parameter.ParameterType);

    private static IEnumerable<Type> Expand(Type type)
    {
        while (type.HasElementType)
        {
            type = type.GetElementType()!;
        }

        return type.IsGenericType
            ? type.GetGenericArguments().SelectMany(Expand).Prepend(type)
            : [type];
    }
}
