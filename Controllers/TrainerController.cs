using GymDemo.Services;
using GymDemo.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymDemo.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;
    public TrainerController(ITrainerService trainerService) => _trainerService = trainerService;

    public IActionResult Index()
    {
        ViewData["Title"] = "Trainers";
        return View(_trainerService.GetAllTrainers());
    }

    public IActionResult Details(int id)
    {
        var trainer = id <= 0 ? null : _trainerService.GetTrainerDetails(id);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = trainer.Name;
        return View(trainer);
    }

    // ---------------- Create ----------------
    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add trainer";
        return View(new CreateTrainerViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTrainerViewModel model)
    {
        ViewData["Title"] = "Add trainer";
        if (!ModelState.IsValid) return View(model);            // gate 1: annotations + age >= 16

        if (!_trainerService.CreateTrainer(model))              // gate 2: unique email / phone
        {
            ModelState.AddModelError("", "Email or phone is already used by another trainer.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer added";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- Edit ----------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var model = id <= 0 ? null : _trainerService.GetTrainerForUpdate(id);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Edit trainer";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdateTrainerViewModel model)
    {
        ViewData["Title"] = "Edit trainer";
        if (!ModelState.IsValid) return View(model);

        var result = _trainerService.UpdateTrainer(id, model);

        if (result is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        if (result == false)
        {
            ModelState.AddModelError("", "Email or phone is already used by another trainer.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer updated";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- Delete ----------------
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var trainer = id <= 0 ? null : _trainerService.GetTrainerDetails(id);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Delete trainer";
        return View(trainer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed([FromRoute] int id)
    {
        var result = _trainerService.DeleteTrainer(id);

        if (result is null) TempData["ErrorMessage"] = "Trainer not found.";
        else if (result == false) TempData["ErrorMessage"] = "This trainer has sessions on record and can't be deleted.";
        else TempData["SuccessMessage"] = "Trainer deleted";

        return RedirectToAction(nameof(Index));
    }
}
