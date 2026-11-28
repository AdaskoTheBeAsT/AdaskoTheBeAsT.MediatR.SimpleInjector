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
public class InvalidRequestPostProcessorTypeException
    : Exception
{
    public InvalidRequestPostProcessorTypeException()
    {
    }

    public InvalidRequestPostProcessorTypeException(string message)
        : base(message)
    {
    }

    public InvalidRequestPostProcessorTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidRequestPostProcessorTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
