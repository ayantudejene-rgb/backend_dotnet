using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class SeedData
{
    public static List<Restaurant> Restaurants() => new()
    {
        new Restaurant { Id = 1,  Name = "Yod Abyssinia",            Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "0911111111", CommissionRate = 0.12m },
        new Restaurant { Id = 2,  Name = "Kategna Restaurant",       Area = "Bole",      DeliveryFeeEtb = 60m, OwnerPhone = "0911111112", CommissionRate = 0.11m },
        new Restaurant { Id = 3,  Name = "Habesha 2000",             Area = "Bole",      DeliveryFeeEtb = 55m, OwnerPhone = "0911111113", CommissionRate = 0.10m },
        new Restaurant { Id = 4,  Name = "Aladdin Restaurant",       Area = "Bole",      DeliveryFeeEtb = 45m, OwnerPhone = "0911111114", CommissionRate = 0.09m },
        new Restaurant { Id = 5,  Name = "Sishu Bistro",             Area = "Bole",      DeliveryFeeEtb = 65m, OwnerPhone = "0911111115", CommissionRate = 0.13m },

        new Restaurant { Id = 6,  Name = "Taitu Hotel Restaurant",   Area = "Piassa",    DeliveryFeeEtb = 40m, OwnerPhone = "0911111116", CommissionRate = 0.08m },
        new Restaurant { Id = 7,  Name = "Castelli Restaurant",      Area = "Piassa",    DeliveryFeeEtb = 50m, OwnerPhone = "0911111117", CommissionRate = 0.12m },
        new Restaurant { Id = 8,  Name = "Abol Restaurant",          Area = "Piassa",    DeliveryFeeEtb = 45m, OwnerPhone = "0911111118", CommissionRate = 0.10m },

        new Restaurant { Id = 9,  Name = "Selam Restaurant",         Area = "Kazanchis", DeliveryFeeEtb = 55m, OwnerPhone = "0911111119", CommissionRate = 0.11m },
        new Restaurant { Id = 10, Name = "Enkutatash Restaurant",    Area = "Kazanchis", DeliveryFeeEtb = 60m, OwnerPhone = "0911111120", CommissionRate = 0.12m },

        new Restaurant { Id = 11, Name = "Bait Al Mandi",            Area = "Megenagna", DeliveryFeeEtb = 70m, OwnerPhone = "0911111121", CommissionRate = 0.14m },
        new Restaurant { Id = 12, Name = "Romina Restaurant",        Area = "Megenagna", DeliveryFeeEtb = 65m, OwnerPhone = "0911111122", CommissionRate = 0.13m, IsActive = false }
    };
    public static List<MenuItem> MenuItems()
    {
        var items = new List<MenuItem>();
        var templates = new (string Name, string Category, decimal BasePrice)[]
        {
            ("Doro Wat", "Main", 320m),
            ("Tibs", "Main", 420m),
            ("Shiro", "Main", 180m),
            ("Kitfo", "Main", 480m),
            ("Injera", "Side", 30m),
            ("Buna", "Beverage", 25m)
        };

        int id = 1;
        for (int restaurantId = 1; restaurantId <= 12; restaurantId++)
        {
            foreach (var t in templates)
            {
                items.Add(new MenuItem
                {
                    Id = id++,
                    RestaurantId = restaurantId,
                    Name = t.Name,
                    Category = t.Category,
                    PriceEtb = t.BasePrice + (restaurantId % 5) * 10m
                });
            }
        }

        return items;
    }
}

