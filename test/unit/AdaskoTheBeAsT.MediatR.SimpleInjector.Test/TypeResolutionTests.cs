using System;
using AdaskoTheBeAsT.MediatR.SimpleInjector.Test.Handlers;
using AwesomeAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using SimpleInjector;
using Xunit;
#if NET462_OR_GREATER
using Xunit.Abstractions;
#endif

namespace AdaskoTheBeAsT.MediatR.SimpleInjector.Test;

public sealed class TypeResolutionTests
    : IDisposable
{
    private readonly Container _container;

    public TypeResolutionTests(ITestOutputHelper output)
    {
        _container = new Container();
        _container.RegisterInstance(new Logger());
        _container.AddMediatR(typeof(Ping));

        _container.RegisterInstance(output);

        // ILoggerFactory that writes to test output
        _container.RegisterSingleton<ILoggerFactory>(() =>
            LoggerFactory.Create(builder =>
            {
                builder.ClearProviders();
#pragma warning disable IDISP004
                builder.AddProvider(new XunitTestOutputLoggerProvider(output));
#pragma warning restore IDISP004
                builder.SetMinimumLevel(LogLevel.Trace);
            }));

        // Wire up ILogger<T> using the factory
        _container.Register(typeof(ILogger<>), typeof(Logger<>), Lifestyle.Singleton);
    }

    [Fact]
    public void ShouldResolveMediator()
    {
        _container.GetInstance<IMediator>().Should().NotBeNull();
    }

    [Fact]
    public void ShouldResolveRequestHandler()
    {
        _container.GetInstance<IRequestHandler<Ping, Pong>>().Should().NotBeNull();
    }

    [Fact]
    public void ShouldResolveVoidRequestHandler()
    {
        _container.GetInstance<IRequestHandler<Ding>>().Should().NotBeNull();
    }

    [Fact]
    public void ShouldResolveNotificationHandlers()
    {
        _container.GetAllInstances<INotificationHandler<Pinged>>().Should().HaveCount(3);
    }

    [Fact]
    public void ShouldResolveFirstDuplicateHandler()
    {
        _container.GetInstance<IRequestHandler<DuplicateTest, string>>().Should().NotBeNull();
        _container.GetInstance<IRequestHandler<DuplicateTest, string>>()
            .Should().BeAssignableTo<DuplicateHandler1>();
    }

    public void Dispose()
    {
        _container.Dispose();
    }
}
