using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LifetimeController : ControllerBase
{
    private readonly IClock _first;
    private readonly IClock _second;

    public LifetimeController(IClock first, IServiceProvider sp)
    {
        _first = first;
        _second = sp.GetRequiredService<IClock>();
    }

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        first = _first.UtcNow,
        second = _second.UtcNow,
        sameInstanceInRequest = ReferenceEquals(_first, _second)
    });
}