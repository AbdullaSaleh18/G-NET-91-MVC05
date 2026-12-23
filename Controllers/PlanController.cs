using GymDemo.Services;
using GymDemo.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymDemo.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _planService;     // the controller talks to the SERVICE only

    public PlanController(IPlanService planService) => _planService = planService;

    public IActionResult Index()
    {
        ViewData["Title"] = "Plans";
        return View(_planService.GetAllPlans());
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (id <= 0) return NotFound();

        var model = _planService.GetPlanForUpdate(id);
        if (model is null) return NotFound();

        ViewData["Title"] = "Edit Plan";
        ViewBag.MaxDays = 365;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
    {
        if (id <= 0) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;
            return View(model);
        }

        var result = _planService.UpdatePlan(id, model);

        if (result is null) return NotFound();                 // null  -> the plan id does not exist

        if (result == false)                                   // false -> rule failed: form again + error
        {
            ModelState.AddModelError("", "An inactive plan can't be edited. Activate it first.");
            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;
            return View(model);
        }

        TempData["SuccessMessage"] = "Plan updated";           // true -> PRG
        return RedirectToAction(nameof(Index));
    }

    // POST because it CHANGES data - never a plain <a> link.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus([FromRoute] int id)
    {
        var isActive = _planService.ToggleStatus(id);

        if (isActive is null)
            TempData["ErrorMessage"] = "That plan no longer exists.";
        else
            TempData["SuccessMessage"] = isActive.Value ? "Plan activated" : "Plan deactivated";

        return RedirectToAction(nameof(Index));
    }
}
