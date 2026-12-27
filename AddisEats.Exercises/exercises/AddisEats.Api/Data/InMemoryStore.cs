using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class InMemoryStore
{
    public static List<Restaurant> Restaurants { get; } = SeedData.Restaurants();
    public static List<MenuItem> MenuItems { get; } = SeedData.MenuItems();
    public static List<Order> Orders { get; } = new();

    private static int _nextOrderId = 1;

    public static int NextOrderId() => _nextOrderId++;
}