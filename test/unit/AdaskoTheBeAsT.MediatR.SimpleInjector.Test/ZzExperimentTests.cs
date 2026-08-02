using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AdaskoTheBeAsT.MediatR.SimpleInjector.Test.Handlers;
using AwesomeAssertions;
using MediatR;
using SimpleInjector;
using Xunit;

namespace AdaskoTheBeAsT.MediatR.SimpleInjector.Test;

public class ZzExperimentTests
{
    [Fact]
    public void ShouldResolveOpenGenericRequestHandlerAndNestedResponseBehavior()
    {
        using var container = new Container();
        container.RegisterSingleton<Logger>();
        container.AddMediatR(config =>
        {
            config.WithHandlerAssemblyMarkerTypes(typeof(ZzExperimentTests));
            config.UsingPipelineProcessorBehaviors(typeof(ExpNestedResponseBehavior<,>));
        });

        container.GetInstance<IRequestHandler<ExpGenericRequest<ExpEntity>, ExpGenericResponse<ExpEntity>>>()
            .Should().BeOfType<ExpGenericRequestHandler<ExpEntity>>();
        container.GetAllInstances<IPipelineBehavior<ExpNestedRequest, ExpGenericResponse<ExpEntity>>>()
            .Should().ContainSingle()
            .Which.Should().BeOfType<ExpNestedResponseBehavior<ExpNestedRequest, ExpEntity>>();
    }

    internal sealed class ExpGenericResponse<T>
    {
        public T? Value { get; set; }
    }

    internal sealed class ExpGenericRequest<T> : IRequest<ExpGenericResponse<T>>
    {
        public T? Value { get; set; }
    }

#pragma warning disable S1144
    internal sealed class ExpGenericRequestHandler<T> : IRequestHandler<ExpGenericRequest<T>, ExpGenericResponse<T>>
    {
        public Task<ExpGenericResponse<T>> Handle(ExpGenericRequest<T> request, CancellationToken cancellationToken)
            => Task.FromResult(new ExpGenericResponse<T> { Value = request.Value });
    }

#pragma warning disable MA0206, RCS1251 // Keep the empty request fixture in the conventional multi-line form.
    internal sealed class ExpNestedRequest : IRequest<ExpGenericResponse<ExpEntity>>
    {
    }
#pragma warning restore MA0206, RCS1251

    internal sealed class ExpNestedResponseBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, ExpGenericResponse<TResponse>>
        where TRequest : notnull, IRequest<ExpGenericResponse<TResponse>>
    {
        public Task<ExpGenericResponse<TResponse>> Handle(
            TRequest request,
            RequestHandlerDelegate<ExpGenericResponse<TResponse>> next,
            CancellationToken cancellationToken)
        {
#pragma warning disable CC0031 // MediatR always supplies the next delegate.
            return next(cancellationToken);
#pragma warning restore CC0031
        }
    }

#pragma warning disable MA0053 // The entity is a base-type constraint in these generic test fixtures.
    internal class ExpEntity
    {
        public int Id { get; set; }
    }
#pragma warning restore MA0053

    internal sealed class ExpConstrainedRequest<T> : IRequest<string>
        where T : ExpEntity
    {
        public List<T>? Items { get; set; }
    }

#pragma warning disable MA0182 // MediatR discovers this handler through assembly scanning.
    internal sealed class ExpConstrainedHandler<T> : IRequestHandler<ExpConstrainedRequest<T>, string>
        where T : ExpEntity
    {
        public Task<string> Handle(ExpConstrainedRequest<T> request, CancellationToken cancellationToken)
            => Task.FromResult(typeof(T).Name);
    }
#pragma warning restore MA0182
}
