using AutoMapper;
using GymDemo.Helpers;
using GymDemo.Models;
using GymDemo.ViewModels;

namespace GymDemo.Mapping;

// All mapping rules in ONE place. Same name + same type -> automatic (Id, Name, Email, Phone...).
// Different shape -> we explain it with ForMember.
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---------------- Plan ----------------
        CreateMap<Plan, PlanViewModel>();

        CreateMap<Plan, UpdatePlanViewModel>()
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Name));

        // VM -> entity: the form only owns Description / DurationDays / Price
        CreateMap<UpdatePlanViewModel, Plan>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        // ---------------- Member: entity -> screen ----------------
        CreateMap<Member, MemberViewModel>()
            // Gender enum -> string: automatic
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))                 // format
            .ForMember(d => d.Address, o => o.MapFrom(s =>
                s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City));                    // combine

        CreateMap<Member, MemberDetailsViewModel>()
            .IncludeBase<Member, MemberViewModel>()
            // a (src, dest) lambda is a plain Func, so ?. is allowed (not allowed inside expression trees)
            .ForMember(d => d.PlanName,            o => o.MapFrom((s, d) => Current(s)?.Plan.Name))                // navigate
            .ForMember(d => d.MembershipStartDate, o => o.MapFrom((s, d) => Current(s)?.StartDate.ToShortDateString())) // format
            .ForMember(d => d.MembershipEndDate,   o => o.MapFrom((s, d) => Current(s)?.EndDate.ToShortDateString()))   // format
            .ForMember(d => d.MembershipStatus,    o => o.MapFrom((s, d) => Status(s, DateTime.Today)));           // calculate

        // ---------------- Member: form <-> entity ----------------
        CreateMap<CreateMemberViewModel, Member>()
            .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForPath(d => d.Address.Street,         o => o.MapFrom(s => s.Street))
            .ForPath(d => d.Address.City,           o => o.MapFrom(s => s.City));
        // Id / CreatedAt: not on the form -> the service sets them

        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.DateOfBirth,    o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street,         o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City,           o => o.MapFrom(s => s.Address.City));

        // Used with Map(model, existingMember): display-only fields are IGNORED so they can never overwrite the entity.
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(d => d.Id,          o => o.Ignore())
            .ForMember(d => d.Name,        o => o.Ignore())
            .ForMember(d => d.DateOfBirth, o => o.Ignore())
            .ForMember(d => d.Gender,      o => o.Ignore())
            .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForPath(d => d.Address.Street,         o => o.MapFrom(s => s.Street))
            .ForPath(d => d.Address.City,           o => o.MapFrom(s => s.City));

        // ---------------- Trainer ----------------
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(d => d.Initials,  o => o.MapFrom(s => Initials(s.Name)))
            .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialties.DisplayName()))   // enum -> "Strength Training"
            .ForMember(d => d.Address,   o => o.MapFrom(s =>
                s.Address.BuildingNumber + " " + s.Address.Street + ", " + s.Address.City));

        CreateMap<Trainer, TrainerDetailsViewModel>()
            .IncludeBase<Trainer, TrainerViewModel>()
            // Gender enum -> string: automatic
            .ForMember(d => d.DateOfBirth,   o => o.MapFrom(s => s.DateOfBirth.ToString("d MMM yyyy")))
            .ForMember(d => d.HireDate,      o => o.MapFrom(s => s.HireDate.ToString("d MMM yyyy")))
            .ForMember(d => d.SessionsCount, o => o.MapFrom(s => s.Sessions.Count));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber.ToString()))
            .ForPath(d => d.Address.Street,         o => o.MapFrom(s => s.Street))
            .ForPath(d => d.Address.City,           o => o.MapFrom(s => s.City));
        // HireDate / CreatedAt: not on the form -> the service sets them

        CreateMap<Trainer, UpdateTrainerViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom((s, d) =>
                int.TryParse(s.Address.BuildingNumber, out var n) ? n : (int?)null))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City,   o => o.MapFrom(s => s.Address.City));

        // Used with Map(model, existingTrainer): the name can't be changed
        CreateMap<UpdateTrainerViewModel, Trainer>()
            .ForMember(d => d.Id,   o => o.Ignore())
            .ForMember(d => d.Name, o => o.Ignore())
            .ForPath(d => d.Address.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber.ToString()))
            .ForPath(d => d.Address.Street,         o => o.MapFrom(s => s.Street))
            .ForPath(d => d.Address.City,           o => o.MapFrom(s => s.City));
    }

    // "Ahmed Ali" -> "AA", "Youssef" -> "Y"
    private static string Initials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        return parts.Length == 1
            ? parts[0][..1].ToUpper()
            : (parts[0][..1] + parts[^1][..1]).ToUpper();
    }

    private static MemberSubscription? Current(Member m)
        => m.MemberSubscriptions.OrderByDescending(x => x.StartDate).FirstOrDefault();

    private static string? Status(Member m, DateTime today)
    {
        var s = Current(m);
        if (s is null) return null;
        if (s.StartDate.Date > today.Date) return "Upcoming";
        if (s.EndDate.Date < today.Date) return "Expired";
        return "Active";
    }
}
