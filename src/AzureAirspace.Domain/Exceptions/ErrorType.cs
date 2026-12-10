namespace AzureAirspace.Domain.Exceptions;

/// <summary>
/// What kind of error an <see cref="AzureAirspaceException"/> is. The API maps each type to its status code.
/// </summary>
public enum ErrorType
{
    /// <summary>The request is malformed (400).</summary>
    Validation,

    /// <summary>The requested resource doesn't exist (404).</summary>
    NotFound,

    /// <summary>The request clashes with the current state, e.g. a seat or gate already taken (409).</summary>
    Conflict,

    /// <summary>The request is well-formed but a business rule refuses it, e.g. a full flight (422).</summary>
    BusinessRule,

    /// <summary>A service this API depends on, e.g. an external API, can't be reached right now (503).</summary>
    Unavailable,
}