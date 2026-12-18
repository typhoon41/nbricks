using System.Linq.Expressions;
using System.Reflection;
using FluentValidation.Internal;

namespace GMForce.Bricks.Initialization.Http;

/// <summary>FluentValidation passes no member for model-level rules and no expression for rules without one.</summary>
internal static class CamelCaseResolver
{
    internal static string ResolvePropertyName(Type _, MemberInfo? memberInfo, LambdaExpression? expression) =>
        ToCamelCase(DefaultPropertyNameResolver(memberInfo, expression));

    private static string DefaultPropertyNameResolver(MemberInfo? memberInfo, LambdaExpression? expression)
    {
        if (expression is null)
        {
            return ResultFrom(memberInfo);
        }

        var chain = PropertyChain.FromExpression(expression);
        return chain.Count > 0 ? chain.ToString() : ResultFrom(memberInfo);
    }

    private static string ResultFrom(MemberInfo? memberInfo) => memberInfo?.Name ?? string.Empty;

    private static string ToCamelCase(string original) =>
        string.IsNullOrEmpty(original) ? string.Empty : $"{char.ToLowerInvariant(original[0])}{original[1..]}";
}
