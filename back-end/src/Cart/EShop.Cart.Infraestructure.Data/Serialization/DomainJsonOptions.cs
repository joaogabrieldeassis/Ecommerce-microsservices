using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace EShop.Cart.Infraestructure.Data.Serialization;

public static class DomainJsonOptions
{
    public static JsonSerializerOptions CreateJsonOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(IncludeNonPublicSetters);
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            TypeInfoResolver = resolver
        };
    }

    private static void IncludeNonPublicSetters(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
            return;

        foreach (var property in typeInfo.Properties)
            AssignNonPublicSetter(typeInfo.Type, property);
    }

    private static void AssignNonPublicSetter(Type type, JsonPropertyInfo property)
    {
        if (property.Set is not null)
            return;

        var setter = FindSetter(type, property.Name);
        if (setter is null)
            return;

        property.Set = (target, value) => setter.Invoke(target, [value]);
    }

    private static MethodInfo? FindSetter(Type? type, string propertyName)
    {
        while (type is not null)
        {
            var declared = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
            var setter = declared?.GetSetMethod(nonPublic: true);
            if (setter is not null)
                return setter;

            type = type.BaseType;
        }

        return null;
    }
}
