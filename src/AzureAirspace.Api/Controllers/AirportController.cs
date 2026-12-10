using AzureAirspace.Api.Contracts.Responses;
using AzureAirspace.Application.Airport.GetAirportInfo;
using Microsoft.AspNetCore.Mvc;

namespace AzureAirspace.Api.Controllers;

[ApiController]
[Route("api/airport-info")]
[Produces("application/json")]
public class AirportController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AirportInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<AirportInfoResponse> GetAirportInfo([FromServices] GetAirportInfoHandler handler)
    {
        AirportInfo airportInfo = handler.Handle();
        return Ok(AirportInfoResponse.From(airportInfo));
    }
}