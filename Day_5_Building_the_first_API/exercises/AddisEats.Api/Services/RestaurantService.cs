using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        return InMemoryStore.Restaurants
            .Where(r => r.IsActive)
            .Where(r => area == null || r.Area == area)
            .OrderBy(r => r.Name)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();
    }

    public Restaurant? GetById(int id) =>
        InMemoryStore.Restaurants.FirstOrDefault(r => r.Id == id);

    public int CountAll(string? area) =>
        InMemoryStore.Restaurants.Count(r => r.IsActive && (area == null || r.Area == area));
}