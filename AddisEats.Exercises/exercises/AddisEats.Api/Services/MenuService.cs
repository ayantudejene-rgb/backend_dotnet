using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private readonly IRestaurantService _restaurants;

    public MenuService(IRestaurantService restaurants) => _restaurants = restaurants;

    public IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category)
    {
        return InMemoryStore.MenuItems
            .Where(m => m.RestaurantId == restaurantId)
            .Where(m => category == null || m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name)
            .ToList();
    }

    public Result<MenuItem> Create(int restaurantId, CreateMenuItemRequest req)
    {
        if (_restaurants.GetById(restaurantId) is null)
            return Result<MenuItem>.Fail("RESTAURANT_NOT_FOUND", "The requested restaurant does not exist.", 404);

        if (req.PriceEtb <= 0m)
            return Result<MenuItem>.Fail("AMOUNT_INVALID", "Amount must be greater than zero ETB.", 422);

        var item = new MenuItem
        {
            Id = InMemoryStore.NextMenuItemId(),
            RestaurantId = restaurantId,
            Name = req.Name,
            Category = req.Category,
            PriceEtb = req.PriceEtb
        };

        InMemoryStore.MenuItems.Add(item);
        return Result<MenuItem>.Ok(item);
    }
}