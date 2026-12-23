using GymDemo.ViewModels;

namespace GymDemo.Services;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();
    MemberDetailsViewModel? GetMemberDetails(int id);          // null = not found
    bool CreateMember(CreateMemberViewModel model);            // false = email/phone already used
    UpdateMemberViewModel? GetMemberForUpdate(int id);         // null = not found
    bool? UpdateMember(int id, UpdateMemberViewModel model);   // null = not found, false = email/phone used
    bool? DeleteMember(int id);                                // null = not found, false = has active membership
}
