using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category);
    Result<MenuItem> Create(int restaurantId, CreateMenuItemRequest req);
}