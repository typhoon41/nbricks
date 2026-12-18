using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;

namespace GMForce.Bricks.Tests.Arrangement.Builders;

internal sealed class ActionExecutingContextBuilder
{
    private readonly ModelStateDictionary _modelState = new();
    private readonly DefaultHttpContext _httpContext = new();
    private readonly Dictionary<string, object?> _arguments = [];

    internal ActionExecutingContextBuilder WithModelState(bool valid)
    {
        if (!valid)
        {
            _modelState.AddModelError("key", "error");
        }

        return this;
    }

    internal ActionExecutingContextBuilder WithHeaders(IReadOnlyDictionary<string, string> headers)
    {
        foreach (var (key, value) in headers)
        {
            _httpContext.Request.Headers[key] = value;
        }

        return this;
    }

    internal ActionExecutingContextBuilder WithServices(IServiceProvider services)
    {
        _httpContext.RequestServices = services;
        return this;
    }

    internal ActionExecutingContextBuilder WithArgument(string name, object? value)
    {
        _arguments[name] = value;
        return this;
    }

    internal ActionExecutingContext Build() =>
        new(new ActionContext(_httpContext, new RouteData(), new ActionDescriptor(), _modelState), [], _arguments, new object());
}
