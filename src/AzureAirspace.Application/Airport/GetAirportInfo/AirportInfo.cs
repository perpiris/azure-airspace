namespace AzureAirspace.Application.Airport.GetAirportInfo;

/// <summary>
/// The airport info to be served to the central command app
/// </summary>
public sealed record AirportInfo(string Code, string Name, string TimeZone, DateTimeOffset LocalTime);