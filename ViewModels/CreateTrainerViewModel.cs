using System.ComponentModel.DataAnnotations;
using GymDemo.Models;

namespace GymDemo.ViewModels;

// No HireDate here: "Hire Date is set automatically ... The user doesn't enter it."
public class CreateTrainerViewModel : IValidatableObject
{
    public const int MinimumAge = 16;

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

    [Required(ErrorMessage = "Choose a specialty")]
    public Specialty? Specialties { get; set; }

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

    // Rule: the trainer must be at least 16 years old (from Date of Birth)
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        var latestAllowed = DateOnly.FromDateTime(DateTime.Today).AddYears(-MinimumAge);
        if (DateOfBirth is not null && DateOfBirth.Value > latestAllowed)
            yield return new ValidationResult($"Trainer must be at least {MinimumAge} years old", new[] { nameof(DateOfBirth) });
    }
}
