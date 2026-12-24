using AddisEats.Api.Models;
using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menu;
    private readonly MenuOptions _options;

    public MenuController(IMenuService menu, IOptions<MenuOptions> options)
    {
        _menu = menu;
        _options = options.Value;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? category, [FromQuery] int page = 1)
    {
        if (page < 1)
            return BadRequest(new { error = "page must be at least 1." });

        return Ok(_menu.GetMenu(category, page, _options.DefaultPageSize));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
        => _menu.GetById(id) is { } found ? Ok(found) : NotFound();

    [HttpPost]
    public IActionResult Create([FromBody] CreateMenuItemRequest request)
    {
        if (request.PriceEtb <= 0m)
            return BadRequest(new { error = "PriceEtb must be positive." });

        var created = _menu.Create(request.Name, request.Category, request.PriceEtb);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}