using System.ComponentModel.DataAnnotations;

namespace GymDemo.ViewModels;

public class UpdatePlanViewModel
{
    [Display(Name = "Name")]
    public string? PlanName { get; set; }   // display only, never copied back

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Range(1, 365, ErrorMessage = "Duration must be 1 - 365 days")]
    [Display(Name = "DurationDays")]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "1", "100000", ErrorMessage = "Price must be between 1 and 100000.")]
    public decimal Price { get; set; }
}
