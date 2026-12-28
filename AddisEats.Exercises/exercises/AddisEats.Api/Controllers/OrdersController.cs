using AddisEats.Api.Extensions;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var result = _orders.GetById(id);
        if (!result.IsSuccess) return result.ToProblem(this);
        return Ok(result.Value!.ToDto());
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        var result = _orders.Place(req);
        if (!result.IsSuccess) return result.ToProblem(this);

        var order = result.Value!;
        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var result = _orders.UpdateStatus(id, req.Status);
        if (!result.IsSuccess) return result.ToProblem(this);
        return Ok(result.Value!.ToDto());
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        var result = _orders.Cancel(id);
        if (!result.IsSuccess) return result.ToProblem(this);
        return NoContent();
    }
}