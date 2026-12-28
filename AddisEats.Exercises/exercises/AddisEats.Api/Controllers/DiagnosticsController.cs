using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DiagnosticsController : ControllerBase
{
    [HttpGet("boom")]
    public IActionResult Boom()
    {
        throw new Exception("Deliberate unhandled exception for middleware verification.");
    }
}