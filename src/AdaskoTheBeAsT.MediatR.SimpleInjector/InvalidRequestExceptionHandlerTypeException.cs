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
public class InvalidRequestExceptionHandlerTypeException
    : Exception
{
    public InvalidRequestExceptionHandlerTypeException()
    {
    }

    public InvalidRequestExceptionHandlerTypeException(string message)
        : base(message)
    {
    }

    public InvalidRequestExceptionHandlerTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidRequestExceptionHandlerTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
