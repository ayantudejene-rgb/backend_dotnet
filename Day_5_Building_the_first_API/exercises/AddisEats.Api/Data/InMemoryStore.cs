using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class InMemoryStore
{
    public static List<Restaurant> Restaurants { get; } = SeedData.Restaurants();
    public static List<MenuItem> MenuItems { get; } = SeedData.MenuItems();
}