using System.ComponentModel.DataAnnotations;

namespace GymDemo.ViewModels;

public class UpdateMemberViewModel
{
    // ---- display only (shown read-only, NEVER copied onto the entity) ----
    public string? Name { get; set; }
    [Display(Name = "Date of Birth")]
    public string? DateOfBirth { get; set; }
    public string? Gender { get; set; }

    // ---- editable ----
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be an Egyptian mobile number (01xxxxxxxxx)")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Building number is required")]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    [Display(Name = "Building No.")]
    public string BuildingNumber { get; set; } = null!;

    [Required(ErrorMessage = "Street is required")]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string City { get; set; } = null!;
}
