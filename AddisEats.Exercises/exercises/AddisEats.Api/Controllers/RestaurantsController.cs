using AddisEats.Api.Extensions;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;
    private readonly IMenuService _menu;

    public RestaurantsController(IRestaurantService service, IMenuService menu)
    {
        _service = service;
        _menu = menu;
    }

    [HttpGet]
    public ActionResult<PagedResult<RestaurantDto>> GetAll([FromQuery] RestaurantQuery q)
    {
        if (q.Page < 1 || q.Limit < 1)
        {
            return Problem(
                statusCode: 400,
                title: "page and limit must be at least 1.",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = "VALIDATION_FAILED",
                    ["traceId"] = HttpContext.TraceIdentifier
                });
        }

        if (q.Limit > 100) q.Limit = 100;

        var results = _service.Search(q).Select(r => r.ToDto()).ToList();
        var total = _service.CountAll(q);

        return Ok(new PagedResult<RestaurantDto>(results, q.Page, q.Limit, total));
    }

    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);
        if (found is null)
        {
            return Problem(
                statusCode: 404,
                title: "The requested restaurant does not exist.",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = "RESTAURANT_NOT_FOUND",
                    ["traceId"] = HttpContext.TraceIdentifier
                });
        }

        return found.ToDto();
    }

    [HttpGet("{id:int}/menu")]
    public IActionResult GetMenu(int id, [FromQuery] string? category)
    {
        if (_service.GetById(id) is null)
        {
            return Problem(
                statusCode: 404,
                title: "The requested restaurant does not exist.",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = "RESTAURANT_NOT_FOUND",
                    ["traceId"] = HttpContext.TraceIdentifier
                });
        }

        var items = _menu.ForRestaurant(id, category)
            .Select(m => m.ToDto()).ToList();

        return Ok(items);
    }

    [HttpPost("{id:int}/menu")]
    public ActionResult<MenuItemDto> CreateMenuItem(int id, [FromBody] CreateMenuItemRequest req)
    {
        var result = _menu.Create(id, req);
        if (!result.IsSuccess) return result.ToProblem(this);

        return CreatedAtAction(nameof(GetMenu), new { id }, result.Value!.ToDto());
    }

    [HttpGet("by-slug/{slug}")]
    public IActionResult GetBySlug(string slug) => Ok(slug);
}