using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    public IReadOnlyList<Restaurant> Search(RestaurantQuery q)
    {
        return InMemoryStore.Restaurants
            .Where(r => r.IsActive)
            .Where(r => q.Area == null || r.Area == q.Area)
            .Where(r => q.Areas.Count == 0 || q.Areas.Contains(r.Area))
            .Where(r => q.MaxFeeEtb == null || r.DeliveryFeeEtb <= q.MaxFeeEtb)
            .OrderBy(r => r.Name)
            .Skip((q.Page - 1) * q.Limit)
            .Take(q.Limit)
            .ToList();
    }

    public Restaurant? GetById(int id) =>
        InMemoryStore.Restaurants.FirstOrDefault(r => r.Id == id);

    public int CountAll(RestaurantQuery q)
    {
        return InMemoryStore.Restaurants
            .Count(r => r.IsActive
                && (q.Area == null || r.Area == q.Area)
                && (q.Areas.Count == 0 || q.Areas.Contains(r.Area))
                && (q.MaxFeeEtb == null || r.DeliveryFeeEtb <= q.MaxFeeEtb));
    }
}