using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IClock _clock;
    private readonly IWebHostEnvironment _env;

    public HealthController(IClock clock, IWebHostEnvironment env)
    {
        _clock = clock;
        _env = env;
    }

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        utcTime = _clock.UtcNow,
        environment = _env.EnvironmentName
    });
}