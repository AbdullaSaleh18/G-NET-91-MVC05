using AutoMapper;
using GymDemo.Repositories;
using GymDemo.ViewModels;

namespace GymDemo.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IMapper _mapper;

    public PlanService(IPlanRepository planRepository, IMapper mapper)
    {
        _planRepository = planRepository;
        _mapper = mapper;
    }

    public IEnumerable<PlanViewModel> GetAllPlans()
        => _mapper.Map<IEnumerable<PlanViewModel>>(_planRepository.GetAll());

    public UpdatePlanViewModel? GetPlanForUpdate(int id)
    {
        var plan = _planRepository.GetById(id);
        return plan is null ? null : _mapper.Map<UpdatePlanViewModel>(plan);
    }

    public bool? UpdatePlan(int id, UpdatePlanViewModel model)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null) return null;

        // Business rule (demo): an inactive plan can't be edited - activate it first.
        if (!plan.IsActive) return false;

        _mapper.Map(model, plan);                 // copy onto the loaded entity
        plan.UpdatedAt = DateTime.UtcNow;         // rule lives here, not in the controller
        _planRepository.Update(plan);
        return true;
    }

    public bool? ToggleStatus(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null) return null;

        plan.IsActive = !plan.IsActive;           // flip
        plan.UpdatedAt = DateTime.UtcNow;
        _planRepository.Update(plan);
        return plan.IsActive;
    }
}
