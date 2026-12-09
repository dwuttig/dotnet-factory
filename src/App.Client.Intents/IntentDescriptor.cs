using System.Reflection;

namespace App.Client.Intents;

public sealed record IntentDescriptor(
    string Name,
    string Title,
    string Description,
    Type IntentType,
    Type ResultType,
    IReadOnlyList<IntentParameterDescriptor> Parameters)
{
    private const string Suffix = "Intent";

    /// <summary>Reads the metadata of an intent type.</summary>
    /// <exception cref="InvalidOperationException">The type is not an intent or lacks metadata.</exception>
    public static IntentDescriptor For(Type intentType)
    {
        ArgumentNullException.ThrowIfNull(intentType);

        var resultType = intentType.GetInterfaces()
            .FirstOrDefault(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IIntent<>))
            ?.GetGenericArguments()[0]
            ?? throw new InvalidOperationException($"'{intentType.FullName}' does not implement IIntent<TResult>.");

        var problems = new List<string>();
        var intent = intentType.GetCustomAttribute<IntentAttribute>();
        if (intent is null || string.IsNullOrWhiteSpace(intent.Title) || string.IsNullOrWhiteSpace(intent.Description))
        {
            problems.Add("[Intent] with a title and a description");
        }

        var nullability = new NullabilityInfoContext();
        var parameters = new List<IntentParameterDescriptor>();
        foreach (var property in intentType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var parameter = property.GetCustomAttribute<IntentParameterAttribute>();
            if (parameter is null || string.IsNullOrWhiteSpace(parameter.Title) || string.IsNullOrWhiteSpace(parameter.Description))
            {
                problems.Add($"[IntentParameter] with a title and a description on '{property.Name}'");
                continue;
            }

            var isRequired = property.PropertyType.IsValueType
                ? Nullable.GetUnderlyingType(property.PropertyType) is null
                : nullability.Create(property).ReadState == NullabilityState.NotNull;
            parameters.Add(new IntentParameterDescriptor(
                property.Name, parameter.Title, parameter.Description, property.PropertyType, isRequired));
        }

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                $"Intent '{intentType.FullName}' is missing: {string.Join("; ", problems)}.");
        }

        var name = intentType.Name.EndsWith(Suffix, StringComparison.Ordinal) && intentType.Name.Length > Suffix.Length
            ? intentType.Name[..^Suffix.Length]
            : intentType.Name;
        return new IntentDescriptor(name, intent!.Title, intent.Description, intentType, resultType, parameters);
    }
}
