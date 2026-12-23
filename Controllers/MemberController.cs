using GymDemo.Services;
using GymDemo.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymDemo.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    public MemberController(IMemberService memberService) => _memberService = memberService;

    // GET /Member
    public IActionResult Index()
    {
        ViewData["Title"] = "Members";
        return View(_memberService.GetAllMembers());
    }

    // GET /Member/Details/5
    public IActionResult Details(int id)
    {
        var member = id <= 0 ? null : _memberService.GetMemberDetails(id);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));            // service returned null -> Index + error toast
        }

        ViewData["Title"] = member.Name;
        return View(member);
    }

    // ---------------- Create ----------------
    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add member";
        return View(new CreateMemberViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {
        ViewData["Title"] = "Add member";

        if (!ModelState.IsValid) return View(model);           // gate 1: annotations

        if (!_memberService.CreateMember(model))               // gate 2: rules that need the database
        {
            ModelState.AddModelError("", "Email or phone is already used by another member.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member added";
        return RedirectToAction(nameof(Index));                // PRG
    }

    // ---------------- Edit ----------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var model = id <= 0 ? null : _memberService.GetMemberForUpdate(id);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = "Edit member";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdateMemberViewModel model)
    {
        ViewData["Title"] = "Edit member";
        if (!ModelState.IsValid) return View(model);

        var result = _memberService.UpdateMember(id, model);

        if (result is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        if (result == false)
        {
            ModelState.AddModelError("", "Email or phone is already used by another member.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member updated";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- Delete: confirm page (GET) -> delete (POST) ----------------
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var member = id <= 0 ? null : _memberService.GetMemberDetails(id);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = "Delete member";
        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed([FromRoute] int id)
    {
        var result = _memberService.DeleteMember(id);

        if (result is null) TempData["ErrorMessage"] = "Member not found.";
        else if (result == false) TempData["ErrorMessage"] = "This member still has a membership (active or upcoming) and can't be removed.";
        else TempData["SuccessMessage"] = "Member deleted";

        return RedirectToAction(nameof(Index));
    }
}
