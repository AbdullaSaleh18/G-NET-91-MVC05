using GymDemo.ViewModels;

namespace GymDemo.Services;

// Services speak ViewModels. Returning bool / null lets the controller decide what to show.
public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlans();
    UpdatePlanViewModel? GetPlanForUpdate(int id);     // null = not found
    bool? UpdatePlan(int id, UpdatePlanViewModel model); // null = not found, false = rule failed, true = saved
    bool? ToggleStatus(int id);                         // null = not found, else the NEW IsActive value
}
