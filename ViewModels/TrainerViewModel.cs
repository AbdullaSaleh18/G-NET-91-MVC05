namespace GymDemo.ViewModels;

// Index cards: everything already formatted
public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Initials { get; set; } = null!;     // "Ahmed Ali" -> "AA"
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Specialty { get; set; } = null!;    // "Strength Training"
    public string Address { get; set; } = null!;      // "12 Tahrir St, Giza"
}
