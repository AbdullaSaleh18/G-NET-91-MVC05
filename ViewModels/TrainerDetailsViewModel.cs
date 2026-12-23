namespace GymDemo.ViewModels;

public class TrainerDetailsViewModel : TrainerViewModel
{
    public string Gender { get; set; } = null!;
    public string DateOfBirth { get; set; } = null!;  // "14 Mar 1990"
    public string HireDate { get; set; } = null!;     // "1 Feb 2023"
    public int SessionsCount { get; set; }
}
