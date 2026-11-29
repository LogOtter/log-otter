using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace LogOtter.HttpPatch;

public static class OptionallyPatchedConfigurationExtensions
{
    extension(JsonSerializerOptions options)
    {
        public JsonSerializerOptions AddOptionallyPatchedOmission()
        {
            var resolver = options.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver();

            options.TypeInfoResolver =
                resolver.WithAddedModifier(typeInfo =>
                {
                    if (typeInfo.Kind != JsonTypeInfoKind.Object)
                    {
                        return;
                    }

                    foreach (var property in typeInfo.Properties)
                    {
                        var existingRule = property.ShouldSerialize;
                        property.ShouldSerialize = (parent, value) =>
                            (existingRule?.Invoke(parent, value) ?? true) &&
                            (value is not IOptionallyPatched patched || patched.IsIncludedInPatch);
                    }
                });

            return options;
        }
    }
}
