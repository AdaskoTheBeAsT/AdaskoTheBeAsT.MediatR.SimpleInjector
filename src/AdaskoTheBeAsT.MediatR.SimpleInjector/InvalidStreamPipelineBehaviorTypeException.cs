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
public class InvalidStreamPipelineBehaviorTypeException
    : Exception
{
    public InvalidStreamPipelineBehaviorTypeException()
    {
    }

    public InvalidStreamPipelineBehaviorTypeException(string message)
        : base(message)
    {
    }

    public InvalidStreamPipelineBehaviorTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidStreamPipelineBehaviorTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
