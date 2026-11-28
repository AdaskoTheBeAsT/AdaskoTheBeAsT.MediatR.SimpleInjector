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
public class InvalidRequestExceptionActionTypeException
    : Exception
{
    public InvalidRequestExceptionActionTypeException()
    {
    }

    public InvalidRequestExceptionActionTypeException(string message)
        : base(message)
    {
    }

    public InvalidRequestExceptionActionTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if NETFRAMEWORK
    protected InvalidRequestExceptionActionTypeException(
        SerializationInfo info,
        StreamingContext context)
        : base(info, context)
    {
    }
#endif
}
