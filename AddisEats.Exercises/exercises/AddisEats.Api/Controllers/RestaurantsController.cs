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
            return BadRequest(new { error = "page and limit must be at least 1." });

        var results = _service.Search(q).Select(r => r.ToDto()).ToList();
        var total = _service.CountAll(q);

        return Ok(new PagedResult<RestaurantDto>(results, q.Page, q.Limit, total));
    }

    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);
        if (found is null) return NotFound();
        return found.ToDto();
    }

    [HttpGet("{id:int}/menu")]
    public IActionResult GetMenu(int id, [FromQuery] string? category)
    {
        if (_service.GetById(id) is null) return NotFound();

        var items = _menu.ForRestaurant(id, category)
            .Select(m => m.ToDto()).ToList();

        return Ok(items);
    }

    [HttpGet("by-slug/{slug}")]
    public IActionResult GetBySlug(string slug) => Ok(slug);
}