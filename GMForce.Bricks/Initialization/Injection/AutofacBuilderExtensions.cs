using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Claims;
using System.Security.Principal;
using Autofac;
using Autofac.Builder;
using Microsoft.AspNetCore.Http;

namespace GMForce.Bricks.Initialization.Injection;

[ExcludeFromCodeCoverage]
public static class AutofacBuilderExtensions
{
    extension(ContainerBuilder builder)
    {
        public IRegistrationBuilder<ClaimsPrincipal, SimpleActivatorData, SingleRegistrationStyle> RegisterPrincipal() =>
            builder.Register(Principal).As<IPrincipal>().InstancePerLifetimeScope();

        public void AncestorRegistration<TDerived, TBase>() where TDerived : TBase where TBase : class =>
            builder.RegisterType<TDerived>()
                   .As<TBase>()
                   .InstancePerLifetimeScope();

        public void DefaultInterfaceRegistration<T>() where T : class =>
            builder.RegisterType<T>()
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();

        public void RegisterSelfLifetimeScope<T>() where T : class =>
            builder.RegisterType<T>()
                   .AsSelf()
                   .InstancePerLifetimeScope();

        public void SingleInterfaceRegistration<T>() where T : class =>
            builder.RegisterType<T>()
                   .AsImplementedInterfaces()
                   .SingleInstance();

        public void SingleSelfRegistration<T>(Func<IComponentContext, T> definition) where T : class =>
            builder.Register(definition)
                   .AsSelf()
                   .SingleInstance();

        public void SingleSelfRegistration<T>() where T : class =>
            builder.RegisterType<T>()
                   .AsSelf()
                   .SingleInstance();

        public void RegisterAllImplementationsIn(Assembly assembly, Type interfaceType) =>
            builder.RegisterAssemblyTypes(assembly)
                   .Where(type => ImplementsInterface(interfaceType, type))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();
    }

    private static ClaimsPrincipal Principal(IComponentContext componentContext) =>
        componentContext.Resolve<IHttpContextAccessor>().HttpContext?.User ??
        throw new InvalidOperationException("The principal is resolved only while a request is in progress.");

    private static bool ImplementsInterface(Type interfaceType, Type concreteType) =>
        concreteType.GetInterfaces().Any(type =>
            (interfaceType.IsGenericTypeDefinition && type.IsGenericType ? type.GetGenericTypeDefinition() : type) == interfaceType);
}
