using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models.Dtos;

public class OrderLineRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Unknown menu item.")]
    public int MenuItemId { get; set; }

    [Range(1, 100, ErrorMessage = "Qty must be between 1 and 100.")]
    public int Qty { get; set; }
}