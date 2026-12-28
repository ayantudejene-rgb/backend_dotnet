using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

public class CreateOrderRequest : IValidatableObject
{
    [Required(ErrorMessage = "Restaurant id is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Area must be between 2 and 60 characters.")]
    public string Area { get; set; } = "";

    [Required(ErrorMessage = "Phone number is required.")]
    [EthiopianMobile(ErrorMessage = "Enter a valid Ethiopian mobile number.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Items are required.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<OrderLineRequest> Items { get; set; } = new();

    public bool IsScheduled { get; set; }

    public DateTime? ScheduledFor { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsScheduled && ScheduledFor is null)
        {
            yield return new ValidationResult(
                "A time is required for scheduled orders.",
                new[] { nameof(ScheduledFor) });
        }
    }
}