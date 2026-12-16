using System.Reflection;
using FluentValidation;

namespace OweMe.Architecture.Tests;

public class ApplicationConventionsTests
{
    private static readonly Assembly Application = Assembly.Load("OweMe.Application");
    private static readonly Assembly Domain = Assembly.Load("OweMe.Domain");

    // Wolverine discovers static Handle/HandleAsync methods on *Handler types; the first parameter is the message.
    private static List<MethodInfo> HandlerMethods() => Application.GetTypes()
        .Where(t => t.Name.EndsWith("Handler", StringComparison.Ordinal))
        .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
        .Where(m => m.Name is "Handle" or "HandleAsync")
        .ToList();

    [Fact]
    public void EveryCommand_Should_HaveValidator()
    {
        // Arrange
        var commands = HandlerMethods()
            .Select(m => m.GetParameters()[0].ParameterType)
            .Where(t => t.Namespace?.Contains(".Commands", StringComparison.Ordinal) == true)
            .ToList();
        Assert.NotEmpty(commands);

        // AddValidatorsFromAssembly registers only public, concrete validators.
        var validated = Application.GetTypes()
            .Where(t => t is { IsVisible: true, IsAbstract: false })
            .SelectMany(t => t.GetInterfaces())
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(i => i.GetGenericArguments()[0])
            .ToHashSet();

        // Act
        var commandsWithoutValidator = commands
            .Where(c => !validated.Contains(c))
            .Select(c => c.FullName)
            .ToList();

        // Assert
        Assert.Empty(commandsWithoutValidator);
    }

    [Fact]
    public void Handlers_ShouldNot_ReturnEnumOrNullable()
    {
        // Arrange
        var handlers = HandlerMethods();
        Assert.NotEmpty(handlers);

        // Act
        var offenders = handlers
            .Where(ReturnsEnumOrNullable)
            .Select(m => $"{m.DeclaringType!.FullName}.{m.Name}")
            .ToList();

        // Assert
        Assert.Empty(offenders);
    }

    private static bool ReturnsEnumOrNullable(MethodInfo method)
    {
        var type = method.ReturnType;
        var nullability = new NullabilityInfoContext().Create(method.ReturnParameter);

        // Look through Task<T> / ValueTask<T> at T.
        if (type.IsGenericType &&
            (type.GetGenericTypeDefinition() == typeof(Task<>) ||
             type.GetGenericTypeDefinition() == typeof(ValueTask<>)))
        {
            type = type.GetGenericArguments()[0];
            nullability = nullability.GenericTypeArguments[0];
        }

        return type.IsEnum
               || Nullable.GetUnderlyingType(type) is not null
               || nullability.ReadState == NullabilityState.Nullable;
    }

    [Fact]
    public void DomainAndApplication_ShouldNot_UseFloatingPoint()
    {
        // Arrange
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                 BindingFlags.Static | BindingFlags.DeclaredOnly;
        var types = Domain.GetTypes().Concat(Application.GetTypes()).ToList();
        Assert.NotEmpty(types);

        // Act: every field, property, parameter and return type in a signature.
        var offenders = new List<string>();
        foreach (var type in types)
        {
            foreach (var field in type.GetFields(all))
                if (IsFloatingPoint(field.FieldType)) offenders.Add($"{type.FullName}.{field.Name}");

            foreach (var property in type.GetProperties(all))
                if (IsFloatingPoint(property.PropertyType)) offenders.Add($"{type.FullName}.{property.Name}");

            foreach (var method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
            {
                if (method is MethodInfo m && IsFloatingPoint(m.ReturnType))
                    offenders.Add($"{type.FullName}.{method.Name} (return)");

                foreach (var parameter in method.GetParameters())
                    if (IsFloatingPoint(parameter.ParameterType))
                        offenders.Add($"{type.FullName}.{method.Name}({parameter.Name})");
            }
        }

        // Assert
        Assert.Empty(offenders);
    }

    // Money is decimal (AGENTS.md); catches double, float?, double[] and List<double>.
    private static bool IsFloatingPoint(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type.GetElementType() ?? type;
        return type == typeof(float) || type == typeof(double)
               || type.IsGenericType && type.GetGenericArguments().Any(IsFloatingPoint);
    }

    [Fact]
    public void DomainIds_Should_BeStronglyTyped()
    {
        // Arrange
        // string is allowed: an external id (e.g. a Keycloak subject) may legitimately be one.
        var primitives = new[] { typeof(Guid), typeof(Guid?), typeof(int), typeof(int?), typeof(long), typeof(long?) };
        var ids = Domain.GetTypes()
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(p => p.Name.EndsWith("Id", StringComparison.Ordinal))
            .ToList();
        Assert.NotEmpty(ids);

        // Act
        var offenders = ids
            .Where(p => primitives.Contains(p.PropertyType))
            .Select(p => $"{p.DeclaringType!.FullName}.{p.Name}")
            .ToList();

        // Assert
        Assert.Empty(offenders);
    }
}
