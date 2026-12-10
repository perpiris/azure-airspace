using Microsoft.Extensions.Options;

namespace AzureAirspace.Application.Airport.GetAirportInfo;

public sealed class GetAirportInfoHandler
{
    private readonly IOptions<AirportInfoOptions> _options;
    private readonly TimeProvider _timeProvider;

    public GetAirportInfoHandler(IOptions<AirportInfoOptions> options, TimeProvider timeProvider)
    {
        _options = options;
        _timeProvider = timeProvider;
    }

    public AirportInfo Handle()
    {
        AirportInfoOptions airport = _options.Value;
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(airport.TimeZone);
        DateTimeOffset localTime = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), timeZone);

        return new AirportInfo(airport.Code, airport.Name, airport.TimeZone, localTime);
    }
}