using System.ComponentModel.DataAnnotations;

namespace AzureAirspace.Application.Airport;

public sealed class AirportInfoOptions
{
    [Required]
    public string Code { get; init; } = string.Empty;

    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string TimeZone { get; init; } = string.Empty;
}