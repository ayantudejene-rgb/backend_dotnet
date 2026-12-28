using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

public class CreateMenuItemRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(40, MinimumLength = 1, ErrorMessage = "Category must be between 1 and 40 characters.")]
    public string Category { get; set; } = "";

    [EtbAmount(ErrorMessage = "Price must be positive and have at most two decimal places.")]
    public decimal PriceEtb { get; set; }
}