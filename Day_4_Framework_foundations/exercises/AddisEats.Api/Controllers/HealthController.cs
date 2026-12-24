using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public HealthController(IWebHostEnvironment env) => _env = env;

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        utcTime = DateTime.UtcNow,
        environment = _env.EnvironmentName
    });
}