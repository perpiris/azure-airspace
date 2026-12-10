using AzureAirspace.Application.Airport.GetAirportInfo;

namespace AzureAirspace.Api.Contracts.Responses;

public sealed record AirportInfoResponse(string Code, string Name, string TimeZone, DateTimeOffset LocalTime)
{
    public static AirportInfoResponse From(AirportInfo airport)
    {
        return new AirportInfoResponse(airport.Code, airport.Name, airport.TimeZone, airport.LocalTime);
    }
}