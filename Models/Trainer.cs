namespace GymDemo.Models;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
    public Specialty Specialties { get; set; }      // property name follows your form field "Specialties"
    public DateOnly HireDate { get; set; }          // set automatically on create
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }        // set automatically on every update
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
