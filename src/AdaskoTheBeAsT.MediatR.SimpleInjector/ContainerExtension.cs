using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MediatR;
using MediatR.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using SimpleInjector;

namespace AdaskoTheBeAsT.MediatR.SimpleInjector;

#pragma warning disable RCS1247 // Fix documentation comment tag.
/// <summary>
/// Extensions to scan for MediatR handlers and registers them in SimpleInjector.
/// - Scans for any handler interface implementations and registers them as <see cref="Lifestyle.Transient"/>
/// - Scans for any
///   <see cref="IRequestPreProcessor{TRequest}"/>
///   <see cref="IRequestPostProcessor{TRequest,TResponse}"/>
///   <see cref="IRequestExceptionHandler{TRequest,TResponse,TException}"/>
///   <see cref="IRequestExceptionAction{TRequest,TException}"/>
///   <see cref="IStreamRequestHandler{TRequest,TException}"/>
///   implementations and registers them as <see cref="Lifestyle.Transient"/> instances
/// Registers <see cref="IMediator"/> as <see cref="Lifestyle.Singleton"/> instances
/// After calling AddMediatR you can use the container to resolve an <see cref="IMediator"/> instance.
/// This scans for any <see cref="IPipelineBehavior{TRequest,TResponse}"/>
/// instances and also if flags for builtin processor behavior are enabled scans for
/// <see cref="RequestPreProcessorBehavior{TRequest,TResponse}"/>
/// <see cref="RequestPostProcessorBehavior{TRequest,TResponse}"/>
/// <see cref="RequestExceptionActionProcessorBehavior{TRequest,TResponse}"/>
/// <see cref="RequestExceptionProcessorBehavior{TRequest,TResponse}"/>.
/// To register behaviors, use method with the open generic or closed generic types.
/// <code>container.Register&lt;Type, Type&gt;();</code>.
/// </summary>
public static class ContainerExtension
#pragma warning restore RCS1247 // Fix documentation comment tag.
{
    /// <summary>
    /// Registers handlers and mediator types from the specified assemblies.
    /// </summary>
    /// <param name="container"><see cref="Container"/>.</param>
    /// <param name="assemblies">Assemblies to scan.</param>
    /// <returns><see cref="Container"/>.</returns>
    public static Container AddMediatR(
        this Container container,
        params Assembly[] assemblies)
    {
        return AddMediatR(
            container,
            config => config.WithAssembliesToScan(assemblies));
    }

    /// <summary>
    /// Registers handlers and mediator types from the specified assemblies.
    /// </summary>
    /// <param name="container"><see cref="Container"/>.</param>
    /// <param name="assemblies">Assemblies to scan.</param>
    /// <returns><see cref="Container"/>.</returns>
    public static Container AddMediatR(
        this Container container,
        IEnumerable<Assembly> assemblies)
    {
        return AddMediatR(
            container,
            config => config.WithAssembliesToScan(assemblies));
    }

    /// <summary>
    /// Registers handlers and mediator types from the assemblies that contain the specified types.
    /// </summary>
    /// <param name="container"><see cref="Container"/>.</param>
    /// <param name="handlerAssemblyMarkerTypes">Types used to mark assemblies to scan.</param>.
    /// <returns><see cref="Container"/>.</returns>
    public static Container AddMediatR(
        this Container container,
        params Type[] handlerAssemblyMarkerTypes)
    {
        return AddMediatR(
            container,
            config => config.WithHandlerAssemblyMarkerTypes(handlerAssemblyMarkerTypes));
    }

    /// <summary>
    /// Registers handlers and mediator types from the assemblies that contain the specified types.
    /// </summary>
    /// <param name="container"><see cref="Container"/>.</param>
    /// <param name="handlerAssemblyMarkerTypes">Types used to mark assemblies to scan.</param>
    /// <returns><see cref="Container"/>.</returns>
    public static Container AddMediatR(
        this Container container,
        IEnumerable<Type> handlerAssemblyMarkerTypes)
    {
        return AddMediatR(
            container,
            config => config.WithHandlerAssemblyMarkerTypes(handlerAssemblyMarkerTypes));
    }

    /// <summary>
    /// Registers handlers and mediator types from the specified assemblies.
    /// </summary>
    /// <param name="container"><see cref="Container"/>.</param>
    /// <param name="configuration">The action used to configure the options.</param>
    /// <returns><see cref="Container"/>.</returns>
    public static Container AddMediatR(
        this Container container,
        Action<MediatRSimpleInjectorConfiguration>? configuration)
    {
        if (container is null)
        {
            throw new ArgumentNullException(nameof(container));
        }

        var serviceConfig = new MediatRSimpleInjectorConfiguration();
        configuration?.Invoke(serviceConfig);

        return SetupContainer(container, serviceConfig);
    }

    internal static Container SetupContainer(
        this Container container,
        MediatRSimpleInjectorConfiguration serviceConfig)
    {
        var uniqueAssemblies = serviceConfig.AssembliesToScan.Distinct().ToArray();
        var customMediatorInstance = serviceConfig.MediatorInstanceCreator();

        RegisterRequiredServices(container, serviceConfig);

        if (customMediatorInstance is null)
        {
            if (serviceConfig.MediatorImplementationType == typeof(Mediator))
            {
                container.Register<IMediator>(
                    () => new Mediator(
                        container.GetInstance<IServiceProvider>(),
                        container.GetInstance<INotificationPublisher>()),
                    serviceConfig.Lifestyle);
            }
            else
            {
                container.Register(
                    typeof(IMediator),
                    serviceConfig.MediatorImplementationType,
                    serviceConfig.Lifestyle);
            }
        }
        else
        {
            container.Register(
                () => customMediatorInstance,
                serviceConfig.Lifestyle);
        }

        container.Register<ISender>(
            () => container.GetInstance<IMediator>(),
            serviceConfig.Lifestyle);
        container.Register<IPublisher>(
            () => container.GetInstance<IMediator>(),
            serviceConfig.Lifestyle);

        RegisterRequestHandlers(container, typeof(IRequestHandler<,>), uniqueAssemblies);
        RegisterRequestHandlers(container, typeof(IRequestHandler<>), uniqueAssemblies);
        RegisterRequestHandlers(container, typeof(IStreamRequestHandler<,>), uniqueAssemblies);
        RegisterNotifications(container, uniqueAssemblies);
        RegisterBehaviors(container, serviceConfig, uniqueAssemblies);
        return container;
    }

    private static void RegisterRequiredServices(
        Container container,
        MediatRSimpleInjectorConfiguration serviceConfig)
    {
        var mediatRServiceConfiguration = new MediatRServiceConfiguration
        {
            LicenseKey = serviceConfig.LicenseKey,
        };

        container.RegisterInstance(mediatRServiceConfiguration);
        container.Register<IServiceProvider>(
            () => new SimpleInjectorServiceProvider(container),
            Lifestyle.Singleton);
        if (serviceConfig.NotificationPublisher is null)
        {
            container.Register(
                typeof(INotificationPublisher),
                serviceConfig.NotificationPublisherType,
                serviceConfig.Lifestyle);
        }
        else
        {
            container.RegisterInstance<INotificationPublisher>(serviceConfig.NotificationPublisher);
        }

        RegisterLicenseService(
            container,
            typeof(IMediator).Assembly.GetType("MediatR.Licensing.LicenseAccessor", throwOnError: true)!,
            mediatRServiceConfiguration,
            usesConfiguration: true);
        RegisterLicenseService(
            container,
            typeof(IMediator).Assembly.GetType("MediatR.Licensing.LicenseValidator", throwOnError: true)!,
            mediatRServiceConfiguration,
            usesConfiguration: false);
    }

    private static void RegisterLicenseService(
        Container container,
        Type serviceType,
        MediatRServiceConfiguration serviceConfiguration,
        bool usesConfiguration)
    {
        var loggerFactoryType = Type.GetType(
            "Microsoft.Extensions.Logging.ILoggerFactory, Microsoft.Extensions.Logging.Abstractions",
            throwOnError: true)!;
        var registration = Lifestyle.Singleton.CreateRegistration(
            serviceType,
            () =>
            {
                var loggerFactory = container.GetRegistration(loggerFactoryType, throwOnFailure: false)?.GetInstance()
                    ?? GetNullLoggerFactory();
                var constructorArguments = usesConfiguration
                    ? new[] { (object)serviceConfiguration, loggerFactory }
                    : new[] { loggerFactory };
                return Activator.CreateInstance(serviceType, constructorArguments)!;
            },
            container);

        container.AddRegistration(serviceType, registration);
    }

    private static object GetNullLoggerFactory()
    {
        var nullLoggerFactoryType = Type.GetType(
            "Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory, Microsoft.Extensions.Logging.Abstractions",
            throwOnError: true)!;
        return nullLoggerFactoryType.GetField("Instance", BindingFlags.Public | BindingFlags.Static)!
            .GetValue(null)!;
    }

    private static void RegisterRequestHandlers(
        Container container,
        Type serviceType,
        Assembly[] assemblies)
    {
        var implementingTypes = container.GetTypesToRegister(
            serviceType,
            assemblies,
            new TypesToRegisterOptions
            {
                IncludeGenericTypeDefinitions = true,
                IncludeComposites = false,
            });
        var closedImplementations = implementingTypes.Where(type => !type.ContainsGenericParameters).ToArray();
        if (closedImplementations.Length > 0)
        {
            container.Register(serviceType, closedImplementations);
        }

        foreach (var openImplementation in implementingTypes.Where(type => type.ContainsGenericParameters))
        {
            container.Register(serviceType, openImplementation);
        }
    }

    private static void RegisterNotifications(
        Container container,
        Assembly[] uniqueAssemblies)
    {
        RegisterIncludingGenericTypeDefinitions(
            container,
            uniqueAssemblies,
            typeof(INotificationHandler<>),
            Type.EmptyTypes);
    }

    private static void RegisterBehaviors(
        Container container,
        MediatRSimpleInjectorConfiguration serviceConfig,
        Assembly[] uniqueAssemblies)
    {
        var processorBehaviors = new List<Type>();

        RegisterBehaviorsAndProcessors(
            container,
            uniqueAssemblies,
            processorBehaviors,
            typeof(RequestExceptionProcessorBehavior<,>),
            typeof(IRequestExceptionHandler<,,>),
            serviceConfig.RequestExceptionProcessorBehaviorEnabled,
            serviceConfig.RequestExceptionHandlerTypes,
            registerProcessorsWhenDisabled: true);

        RegisterBehaviorsAndProcessors(
            container,
            uniqueAssemblies,
            processorBehaviors,
            typeof(RequestExceptionActionProcessorBehavior<,>),
            typeof(IRequestExceptionAction<,>),
            serviceConfig.RequestExceptionActionProcessorBehaviorEnabled,
            serviceConfig.RequestExceptionActionTypes,
            registerProcessorsWhenDisabled: true);

        RegisterBehaviorsAndProcessors(
            container,
            uniqueAssemblies,
            processorBehaviors,
            typeof(RequestPreProcessorBehavior<,>),
            typeof(IRequestPreProcessor<>),
            serviceConfig.RequestPreProcessorBehaviorEnabled,
            serviceConfig.RequestPreProcessorTypes);

        RegisterBehaviorsAndProcessors(
            container,
            uniqueAssemblies,
            processorBehaviors,
            typeof(RequestPostProcessorBehavior<,>),
            typeof(IRequestPostProcessor<,>),
            serviceConfig.RequestPostProcessorBehaviorEnabled,
            serviceConfig.RequestPostProcessorTypes);

        processorBehaviors.AddRange(serviceConfig.PipelineBehaviorTypes);

        var behaviorsRequiringExplicitClosure = processorBehaviors
            .Where(HasNestedGenericResponseType)
            .ToArray();
        container.Collection.Register(
            typeof(IPipelineBehavior<,>),
            processorBehaviors.Except(behaviorsRequiringExplicitClosure));
        foreach (var behaviorType in behaviorsRequiringExplicitClosure)
        {
            RegisterClosedBehaviors(container, behaviorType, uniqueAssemblies);
        }

        container.Collection.Register(typeof(IStreamPipelineBehavior<,>), serviceConfig.StreamPipelineBehaviorTypes);
    }

#pragma warning disable S107 // These parameters reflect the registration inputs and are all required.
    private static void RegisterBehaviorsAndProcessors(
        Container container,
        Assembly[] uniqueAssemblies,
        List<Type> behaviorTypes,
        Type behaviourType,
        Type processorType,
        bool behaviourEnabled,
        ICollection<Type> implementingTypes,
        bool registerProcessorsWhenDisabled = false)
    {
        if (behaviourEnabled)
        {
            behaviorTypes.Add(behaviourType);
            RegisterIncludingGenericTypeDefinitions(
                container,
                uniqueAssemblies,
                processorType,
                implementingTypes);
        }
        else if (registerProcessorsWhenDisabled)
        {
            RegisterIncludingGenericTypeDefinitions(
                container,
                uniqueAssemblies,
                processorType,
                implementingTypes);
        }
        else
        {
            container.Collection.Register(processorType, Enumerable.Empty<Type>());
        }
    }
#pragma warning restore S107

    private static void RegisterIncludingGenericTypeDefinitions(
        Container container,
        Assembly[] uniqueAssemblies,
        Type type,
        ICollection<Type> implementingTypes)
    {
        if (implementingTypes.Count > 0)
        {
            container.Collection.Register(type, implementingTypes);
            return;
        }

        // we have to do this because by default, generic type definitions (such as the Constrained Notification Handler) won't be registered
        var implementingTypes2 = container.GetTypesToRegister(
            type,
            uniqueAssemblies,
            new TypesToRegisterOptions
            {
                IncludeGenericTypeDefinitions = true,
                IncludeComposites = false,
            });

        container.Collection.Register(type, implementingTypes2);
    }

    private static bool HasNestedGenericResponseType(Type behaviorType)
    {
        if (!behaviorType.ContainsGenericParameters)
        {
            return false;
        }

        var pipelineInterface = behaviorType.GetInterfaces().FirstOrDefault(
            type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>));
        return pipelineInterface?.GetGenericArguments()[1].IsGenericType == true;
    }

    private static void RegisterClosedBehaviors(
        Container container,
        Type openBehaviorType,
        IEnumerable<Assembly> assemblies)
    {
        var pipelineInterface = openBehaviorType.GetInterfaces().First(
            type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>));
        var requestPattern = pipelineInterface.GetGenericArguments()[0];
        var responsePattern = pipelineInterface.GetGenericArguments()[1];
        var behaviorParameters = openBehaviorType.GetGenericArguments();

        var requestAndResponseTypes = assemblies
            .SelectMany(assembly => assembly.DefinedTypes)
            .Where(type => !type.IsAbstract && !type.IsInterface && !type.ContainsGenericParameters)
            .SelectMany(type => type.GetInterfaces()
                .Where(@interface => @interface.IsGenericType && @interface.GetGenericTypeDefinition() == typeof(IRequest<>))
                .Select(@interface => new
                {
                    RequestType = type.AsType(),
                    ResponseType = @interface.GetGenericArguments()[0],
                }));

        foreach (var requestAndResponseType in requestAndResponseTypes)
        {
            var bindings = new Dictionary<Type, Type>();
            if (!TryMatchType(requestPattern, requestAndResponseType.RequestType, bindings)
                || !TryMatchType(responsePattern, requestAndResponseType.ResponseType, bindings)
                || !behaviorParameters.All(bindings.ContainsKey))
            {
                continue;
            }

            try
            {
                var closedBehaviorType = openBehaviorType.MakeGenericType(
                    behaviorParameters.Select(parameter => bindings[parameter]).ToArray());
                var closedServiceType = typeof(IPipelineBehavior<,>).MakeGenericType(
                    requestAndResponseType.RequestType,
                    requestAndResponseType.ResponseType);
                container.Collection.Append(closedServiceType, closedBehaviorType);
            }
#pragma warning disable CC0004 // Invalid generic constructions are intentionally skipped.
            catch (ArgumentException)
            {
                // Ignore request types that do not meet the behavior's generic constraints.
            }
#pragma warning restore CC0004
        }
    }

    private static bool TryMatchType(Type pattern, Type concrete, IDictionary<Type, Type> bindings)
    {
        if (pattern.IsGenericParameter)
        {
            if (bindings.TryGetValue(pattern, out var existingBinding))
            {
                return existingBinding == concrete;
            }

            bindings[pattern] = concrete;
            return true;
        }

        if (!pattern.IsGenericType || !concrete.IsGenericType
            || pattern.GetGenericTypeDefinition() != concrete.GetGenericTypeDefinition())
        {
            return pattern == concrete;
        }

        return pattern.GetGenericArguments()
            .Zip(concrete.GetGenericArguments(), (patternArgument, concreteArgument) =>
                TryMatchType(patternArgument, concreteArgument, bindings))
            .All(match => match);
    }
}
