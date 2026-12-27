using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);
}