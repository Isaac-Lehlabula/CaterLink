using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace CaterLink.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/diagnostics")]
public sealed class DiagnosticsController : ControllerBase
{
    [HttpGet("ping")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Ping()
    {
        return Ok(new { status = "ok", serverTimeUtc = DateTimeOffset.UtcNow });
    }
}
