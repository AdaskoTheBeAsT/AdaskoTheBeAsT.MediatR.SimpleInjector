using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace AdaskoTheBeAsT.MediatR.SimpleInjector.Test.Handlers;

#pragma warning disable MA0182
internal sealed class InternalPingHandler : IRequestHandler<InternalPing>
{
    public Task Handle(InternalPing request, CancellationToken cancellationToken) => Task.CompletedTask;
}
#pragma warning restore MA0182
