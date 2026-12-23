using System.ComponentModel.DataAnnotations;
using GymDemo.Models;

namespace GymDemo.ViewModels;

public class UpdateTrainerViewModel
{
    public string? Name { get; set; }          // display only (hidden input) - the mapper IGNORES it

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be an Egyptian mobile number (01xxxxxxxxx)")]
    public string Phone { get; set; } = null!;

    public Specialty Specialties { get; set; }

    [Required(ErrorMessage = "Building number is required")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
    [Display(Name = "Building Number")]
    public int? BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string City { get; set; } = null!;
}
