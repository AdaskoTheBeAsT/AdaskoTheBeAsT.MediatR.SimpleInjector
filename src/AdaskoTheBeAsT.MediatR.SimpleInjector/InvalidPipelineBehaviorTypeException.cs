using System;
using System.Diagnostics.CodeAnalysis;
#if NETFRAMEWORK
using System.Runtime.Serialization;
#endif

namespace AdaskoTheBeAsT.MediatR.SimpleInjector;

[ExcludeFromCodeCoverage]
#if NETFRAMEWORK
[Serializable]
#endif
public class InvalidPipelineBehaviorTypeException
    : Exception
{
    public InvalidPipelineBehaviorTypeException()
    {
    }

    public InvalidPipelineBehaviorTypeException(string message)
        : base(message)
    {
    }

    public InvalidPipelineBehaviorTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidPipelineBehaviorTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
