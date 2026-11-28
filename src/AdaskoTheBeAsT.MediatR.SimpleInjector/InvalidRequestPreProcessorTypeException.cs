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
public class InvalidRequestPreProcessorTypeException
    : Exception
{
    public InvalidRequestPreProcessorTypeException()
    {
    }

    public InvalidRequestPreProcessorTypeException(string message)
        : base(message)
    {
    }

    public InvalidRequestPreProcessorTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidRequestPreProcessorTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
