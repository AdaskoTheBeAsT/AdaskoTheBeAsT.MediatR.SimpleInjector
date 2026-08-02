# MediatR.SimpleInjector

> Seamless MediatR integration for SimpleInjector with automatic configuration and convention-based registration

[![CodeFactor](https://www.codefactor.io/repository/github/adaskothebeast/adaskothebeast.mediatr.simpleinjector/badge)](https://www.codefactor.io/repository/github/adaskothebeast/adaskothebeast.mediatr.simpleinjector)
[![Build Status](https://img.shields.io/azure-devops/build/adaskothebeast/AdaskoTheBeAsT.MediatR.SimpleInjector/17)](https://img.shields.io/azure-devops/build/adaskothebeast/AdaskoTheBeAsT.MediatR.SimpleInjector/17)
![Azure DevOps tests](https://img.shields.io/azure-devops/tests/AdaskoTheBeAsT/AdaskoTheBeAsT.MediatR.SimpleInjector/17)
![Azure DevOps coverage](https://img.shields.io/azure-devops/coverage/AdaskoTheBeAsT/AdaskoTheBeAsT.MediatR.SimpleInjector/17?style=plastic)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=AdaskoTheBeAsT_AdaskoTheBeAsT.MediatR.SimpleInjector&metric=alert_status)](https://sonarcloud.io/dashboard?id=AdaskoTheBeAsT_AdaskoTheBeAsT.MediatR.SimpleInjector)
![Sonar Coverage](https://img.shields.io/sonar/coverage/AdaskoTheBeAsT_AdaskoTheBeAsT.MediatR.SimpleInjector?server=https%3A%2F%2Fsonarcloud.io&style=plastic)
![Nuget](https://img.shields.io/nuget/dt/AdaskoTheBeAsT.MediatR.SimpleInjector)

## Why This Library?

If you're using **MediatR** with **SimpleInjector**, this library eliminates all the boilerplate. It provides:

- **One-line setup** - Scan assemblies and auto-register all handlers, behaviors, and processors
- **Smart defaults** - Works out of the box with sensible conventions
- **ASP.NET Core magic** - Automatic `HttpContext.RequestAborted` token propagation to MediatR requests
- **Flexible configuration** - Override anything when you need fine-grained control
- **Full MediatR support** - Handlers, notifications, streams, behaviors, pre/post processors, and exception handling
- **.NET 10 ready** - Updated to the latest .NET and MediatR versions

---

## Quick Start

### For ASP.NET Core Projects

**Install the package:**

```bash
dotnet add package AdaskoTheBeAsT.MediatR.SimpleInjector.AspNetCore
```

**Register MediatR:**

```cs
using AdaskoTheBeAsT.MediatR.SimpleInjector;

// In your Startup.cs or Program.cs
container.AddMediatRAspNetCore(typeof(Startup));
```

That's it! All handlers in the assembly containing `Startup` are registered, and cancellation tokens from HTTP requests are automatically passed to MediatR.

### For Other Project Types (Console, WPF, etc.)

**Install the package:**

```bash
dotnet add package AdaskoTheBeAsT.MediatR.SimpleInjector
```

**Register MediatR:**

```cs
using AdaskoTheBeAsT.MediatR.SimpleInjector;

container.AddMediatR(typeof(MyHandler));
```

---

## What Gets Registered?

By default, the library registers:

| Interface | Lifestyle |
|-----------|-----------|
| `IMediator` | Singleton |
| `IRequestHandler<TRequest, TResponse>` | Transient |
| `INotificationHandler<TNotification>` | Transient |
| `IStreamRequestHandler<TRequest, TResponse>` | Transient |

---

## Common Usage Patterns

### Scanning Multiple Assemblies

```cs
// By marker types
container.AddMediatR(typeof(MyHandler), typeof(AnotherHandler));

// By assembly instances
container.AddMediatR(assembly1, assembly2, assembly3);
```

### Scanning All Assemblies in Your Solution

```cs
public static class MediatRConfigurator
{
    private const string NamespacePrefix = "YourCompany.YourApp";

    public static void Configure(Container container)
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName.StartsWith(NamespacePrefix, StringComparison.OrdinalIgnoreCase))
            .ToList();
            
        container.AddMediatR(assemblies.ToArray());
    }
}
```

### ASP.NET Core with Multiple Assemblies

```cs
container.AddMediatRAspNetCore(
    typeof(Startup),           // Web project
    typeof(CreateOrderHandler), // Application layer
    typeof(SendEmailHandler)    // Infrastructure layer
);
```

---

## Configuration Options

### Change IMediator Lifestyle

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.AsScoped(); // Default is Singleton
});
```

### Use Custom IMediator Implementation

```cs
container.AddMediatR(cfg =>
{
    cfg.Using<MyCustomMediator>();
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
});
```

### Mock IMediator for Testing

```cs
var mockMediator = new Mock<IMediator>();
container.AddMediatR(cfg =>
{
    cfg.Using(() => mockMediator.Object);
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
});
```

---

## Advanced Configuration

### Pipeline Behaviors

**Enable all built-in MediatR behaviors:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.UsingBuiltinPipelineProcessorBehaviors(true);
});
```

This registers:
- `RequestPreProcessorBehavior<,>` + all `IRequestPreProcessor<>` implementations
- `RequestPostProcessorBehavior<,>` + all `IRequestPostProcessor<,>` implementations
- `RequestExceptionProcessorBehavior<,>` + all `IRequestExceptionHandler<,,>` implementations
- `RequestExceptionActionProcessorBehavior<,>` + all `IRequestExceptionAction<,>` implementations

**Enable specific behaviors only:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.UsingBuiltinPipelineProcessorBehaviors(
        requestPreProcessorBehaviorEnabled: true,
        requestPostProcessorBehaviorEnabled: false,
        requestExceptionProcessorBehaviorEnabled: true,
        requestExceptionActionProcessorBehaviorEnabled: false);
});
```

**Add custom pipeline behaviors:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.UsingPipelineProcessorBehaviors(
        typeof(LoggingBehavior<,>),
        typeof(ValidationBehavior<,>),
        typeof(TransactionBehavior<,>));
});
```

**Add custom stream pipeline behaviors:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.UsingStreamPipelineBehaviors(typeof(StreamLoggingBehavior<,>));
});
```

### Notification Publishers

**Use ForeachAwait (default):**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.WithNotificationPublisherForeachAwait();
});
```

**Use TaskWhenAll for parallel execution:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.WithNotificationPublisherTaskWhenAll();
});
```

**Use custom notification publisher:**

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.WithNotificationPublisherCustom<MyCustomPublisher>();
});
```

### Fine-Grained Processor Control

Control exactly which pre/post processors and exception handlers get registered:

```cs
container.AddMediatR(cfg =>
{
    cfg.WithHandlerAssemblyMarkerTypes(typeof(MyHandler));
    cfg.UsingBuiltinPipelineProcessorBehaviors(
        requestPreProcessorBehaviorEnabled: true,
        requestPostProcessorBehaviorEnabled: true,
        requestExceptionProcessorBehaviorEnabled: true,
        requestExceptionActionProcessorBehaviorEnabled: true);
    
    // Register specific processors in order
    cfg.WithRequestPreProcessorTypes(
        typeof(LoggingPreProcessor<>),
        typeof(ValidationPreProcessor<>));
    
    cfg.WithRequestPostProcessorTypes(
        typeof(CacheInvalidationPostProcessor<,>),
        typeof(NotificationPostProcessor<,>));
    
    cfg.WithRequestExceptionProcessorTypes(
        typeof(LoggingExceptionProcessor<,,>),
        typeof(RetryExceptionProcessor<,,>));
    
    cfg.WithRequestExceptionActionProcessorTypes(
        typeof(AlertingExceptionAction<,>));
});
```

---

## Package Information

| Package | NuGet |
|---------|-------|
| AdaskoTheBeAsT.MediatR.SimpleInjector | [![NuGet](https://img.shields.io/nuget/v/AdaskoTheBeAsT.MediatR.SimpleInjector.svg)](https://www.nuget.org/packages/AdaskoTheBeAsT.MediatR.SimpleInjector/) |
| AdaskoTheBeAsT.MediatR.SimpleInjector.AspNetCore | [![NuGet](https://img.shields.io/nuget/v/AdaskoTheBeAsT.MediatR.SimpleInjector.AspNetCore.svg)](https://www.nuget.org/packages/AdaskoTheBeAsT.MediatR.SimpleInjector.AspNetCore/) |
| AdaskoTheBeAsT.MediatR.SimpleInjector.AspNet | [![NuGet](https://img.shields.io/nuget/v/AdaskoTheBeAsT.MediatR.SimpleInjector.AspNet.svg)](https://www.nuget.org/packages/AdaskoTheBeAsT.MediatR.SimpleInjector.AspNet/) |

### Compatibility

- **.NET Standard 2.0+** - Works with .NET Framework 4.6.1+, .NET Core 2.0+, .NET 5+
- **MediatR 13.1.0+** - Latest MediatR version
- **SimpleInjector 5.5.0+** - Latest SimpleInjector version

---

## Running Tests Locally

```bash
dotnet test
```

The test suite needs a MediatR license key. MediatR resolves it from the environment
(`MEDIATR_LICENSE_KEY`, then the shared `LUCKYPENNY_LICENSE_KEY`) unless a key is passed explicitly
via `WithLicenseKey(...)`. In CI the value comes from the `MEDIATR_LICENSE_KEY` GitHub secret
(see `.github/workflows/ci.yml`).

To supply it locally, copy the template and fill in your key:

```bash
cp .env.example .env
```

```dotenv
MEDIATR_LICENSE_KEY=your-license-key
```

`.env` is git ignored, so the key never lands in the repository. A module initializer in the test
projects (`test/TestEnvironment.cs`, linked into every test project) uses
[dotenv.net](https://github.com/bolorundurowb/dotenv.net) to probe upwards from the test output
directory for the nearest `.env` and exports every `KEY=VALUE` entry into the test process before
the first mediator is resolved. Variables that are already set in the environment are never
overwritten, so CI values always win over the file.

This works the same for `dotnet test` and for the test runners in Visual Studio, Rider, and VS Code.
If you prefer not to keep a file in the working tree, set a user-level environment variable instead
(`setx MEDIATR_LICENSE_KEY "your-license-key"` on Windows) and restart your IDE or shell.

Because the test projects also target .NET Framework (net462 - net481), the suite has to be run on
Windows.

---

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## Credits

Special thanks to:

- **Jimmy Bogard** - For creating [MediatR](https://github.com/jbogard/MediatR)
- **Steven van Deursen** - For creating [SimpleInjector](https://github.com/simpleinjector/SimpleInjector)
- **Sebastian Kleinschmager** - For the [automatic RequestAborted token passing idea](https://github.com/jbogard/MediatR/issues/496)
- **Konrad Rudolph** - For the [IsAssignableToGenericType implementation](https://gist.github.com/klmr/4174727)

This library was inspired by `MediatR.Extensions.Microsoft.DependencyInjection` and adapted for SimpleInjector's unique capabilities.

---

<div align="center">

**[⭐ Star this repo](https://github.com/AdaskoTheBeAsT/AdaskoTheBeAsT.MediatR.SimpleInjector)** if you find it useful!

Made with ❤️ by [Adam "AdaskoTheBeAsT" Pluciński](https://github.com/AdaskoTheBeAsT)

</div>
