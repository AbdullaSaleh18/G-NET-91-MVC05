namespace GymDemo.Models;

public class MemberSubscription
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int PlanId { get; set; }
    public Plan Plan { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Active (running now) or Upcoming (starts later) = not finished yet.
    // Used by the "can't delete a member who still has a membership" rule.
    public bool IsLive(DateTime today) => EndDate.Date >= today.Date;
}
