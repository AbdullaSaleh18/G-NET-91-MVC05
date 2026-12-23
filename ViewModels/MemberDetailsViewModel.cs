namespace GymDemo.ViewModels;

// Details = everything in MemberViewModel + current membership info
public class MemberDetailsViewModel : MemberViewModel
{
    public string? PlanName { get; set; }
    public string? MembershipStatus { get; set; }      // Active / Upcoming / Expired / null
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
}
