using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentProvider _provider;

    public PaymentsController(IPaymentProvider provider) => _provider = provider;

    [HttpGet("provider")]
    public IActionResult Get() => Ok(new { provider = _provider.Name });
}