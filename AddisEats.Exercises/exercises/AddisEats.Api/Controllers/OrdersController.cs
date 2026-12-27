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
        var found = _orders.GetById(id);
        if (found is null) return NotFound();
        return found.ToDto();
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        if (req.Qty <= 0)
            return BadRequest(new { error = "Qty must be positive." });

        try
        {
            var order = _orders.Create(req);
            return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var updated = _orders.UpdateStatus(id, req.Status);
        if (updated is null) return NotFound();
        return updated.ToDto();
    }
}