using System.ComponentModel.DataAnnotations;
using GymDemo.Models;

namespace GymDemo.ViewModels;

public class CreateMemberViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 - 50 characters")]
    [Display(Name = "Full name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be an Egyptian mobile number (01xxxxxxxxx)")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Date of birth is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateOnly? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    // Flat shape: address fields sit directly on the form model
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

    // Server-side only rule (shows that not every rule has a client-side twin)
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DateOfBirth is not null && DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult("Date of birth can't be in the future", new[] { nameof(DateOfBirth) });
    }
}
