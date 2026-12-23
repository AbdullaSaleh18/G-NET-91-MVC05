using AutoMapper;
using GymDemo.Models;
using GymDemo.Repositories;
using GymDemo.ViewModels;

namespace GymDemo.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
        => _mapper.Map<IEnumerable<MemberViewModel>>(_memberRepository.GetAll());

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        var member = _memberRepository.GetById(id);
        return member is null ? null : _mapper.Map<MemberDetailsViewModel>(member);
    }

    public bool CreateMember(CreateMemberViewModel model)
    {
        // Gate 2 (needs the database): unique email / phone
        if (_memberRepository.EmailExists(model.Email) || _memberRepository.PhoneExists(model.Phone))
            return false;

        var member = _mapper.Map<Member>(model);   // new object: fine for Create
        member.CreatedAt = DateTime.UtcNow;        // the server sets it, not the form
        _memberRepository.Add(member);
        return true;
    }

    public UpdateMemberViewModel? GetMemberForUpdate(int id)
    {
        var member = _memberRepository.GetById(id);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public bool? UpdateMember(int id, UpdateMemberViewModel model)
    {
        var member = _memberRepository.GetById(id);          // load FIRST
        if (member is null) return null;

        if (_memberRepository.EmailExists(model.Email, excludeId: id) ||
            _memberRepository.PhoneExists(model.Phone, excludeId: id))
            return false;                                     // still unique - ignoring myself

        _mapper.Map(model, member);                           // onto the EXISTING entity: Id/Photo/CreatedAt survive
        member.UpdatedAt = DateTime.UtcNow;
        _memberRepository.Update(member);
        return true;
    }

    public bool? DeleteMember(int id)
    {
        var member = _memberRepository.GetById(id);
        if (member is null) return null;

        // Business rule: a member with an Active or Upcoming membership can't be removed
        if (member.MemberSubscriptions.Any(s => s.IsLive(DateTime.Today)))
            return false;

        _memberRepository.Delete(member);
        return true;
    }
}
