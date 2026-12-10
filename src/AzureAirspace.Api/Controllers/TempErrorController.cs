using AzureAirspace.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AzureAirspace.Api.Controllers;

[ApiController]
[Route("api/temp-error")]
public class TempErrorController : ControllerBase
{
    [HttpGet("conflict")]
    public IActionResult Conflict409() => throw new AzureAirspaceException("Seat 14C is already taken.", "seat.taken", ErrorType.Conflict);

    [HttpGet("rule")]
    public IActionResult Rule422() => throw new AzureAirspaceException("Check-in is closed.", "checkin.closed", ErrorType.BusinessRule);

    [HttpGet("crash")]
    public IActionResult Crash() => throw new InvalidOperationException("Something broke inside.");
}