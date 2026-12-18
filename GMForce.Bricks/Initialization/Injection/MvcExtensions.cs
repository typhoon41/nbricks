using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;
using FluentValidation;
using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Initialization.Http;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace GMForce.Bricks.Initialization.Injection;

[ExcludeFromCodeCoverage]
public static class MvcExtensions
{
    private static readonly IEnumerable<Func<FilterCollection, IFilterMetadata>> DefaultFilters = [
        filters => filters.Add<FluentValidationFilter>(),
        filters => filters.Add<DomainConflictFilter>(),
        filters => filters.Add<RollbackTransactionFilter>(),
        filters => filters.Add<TransactionFilter>()
    ];

    extension(IServiceCollection services)
    {
        public IMvcBuilder AddMvc(IEnumerable<Func<FilterCollection, IFilterMetadata>> filters, IEnumerable<JsonConverter> converters,
            params Assembly[] assemblies)
        {
            var result = services.AddControllers(options =>
            {
                foreach (var filter in filters.Union(DefaultFilters))
                {
                    _ = filter(options.Filters);
                }
            })
            .AddJsonOptions(options =>
            {
                foreach (var converter in converters)
                {
                    options.JsonSerializerOptions.Converters.Add(converter);
                }
            })
            .ConfigureApiBehaviorOptions(options => options.SuppressMapClientErrors = true);
            _ = services.AddValidatorsFromAssemblies(assemblies);
            _ = services.AddFluentValidationRulesToOpenApi();
            ValidationExtensions.UseCamelCasePropertyNames();
            return result;
        }
    }
}
