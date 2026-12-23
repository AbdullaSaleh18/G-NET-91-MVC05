namespace GymDemo.ViewModels;

// Index: already formatted for the screen -> the view just prints it.
public class MemberViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Gender { get; set; } = null!;        // enum -> string (AutoMapper does it)
    public string DateOfBirth { get; set; } = null!;   // formatted
    public string Address { get; set; } = null!;       // 3 fields -> one string
}
