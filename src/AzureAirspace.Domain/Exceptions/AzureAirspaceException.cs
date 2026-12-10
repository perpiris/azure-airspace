namespace AzureAirspace.Domain.Exceptions;

/// <summary>
/// An expected error, thrown from Domain or Application. The global exception handler turns it into a
/// ProblemDetails response: the status code comes from <see cref="ErrorType"/>, the message becomes
/// <c>detail</c> and the error code becomes <c>errorCode</c>.
/// </summary>
public sealed class AzureAirspaceException : Exception
{
    public AzureAirspaceException(string message, string errorCode, ErrorType errorType)
        : base(message)
    {
        ErrorCode = errorCode;
        ErrorType = errorType;
    }

    public string ErrorCode { get; }

    public ErrorType ErrorType { get; }
}