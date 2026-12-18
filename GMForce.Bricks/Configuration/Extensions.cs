using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace GMForce.Bricks.Configuration;

[ExcludeFromCodeCoverage]
public static class Extensions
{
    extension(IConfiguration configuration)
    {
        public T ResolveFrom<T>(string sectionName) => configuration.GetSection(sectionName).Get<T>() ??
            throw new InvalidOperationException($"Section is missing from configuration. Section Name: {sectionName}");
    }
}
