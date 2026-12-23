# Session 04 Demo — Service Layer · Client Validation · Member CRUD · AutoMapper

Builds on the Session 03 project (Repository, DI, Plan Edit, ViewModels, PRG, TempData, toasts).

## Run
1. .NET 8 SDK + SQL Server. Check `GymDemo/appsettings.json`.
2. The database name is now **GymDb05** (so EnsureCreated builds the new Member tables fresh).
3. `cd GymDemo && dotnet restore && dotnet run`   (first run creates + seeds Plans and 3 Members)
4. Tests: `cd GymDemo.Tests && dotnet test`

## Layers
Controller (HTTP) -> IService (rules + AutoMapper) -> IRepository (EF Core) -> GymDbContext
Services speak ViewModels. Repositories speak Entities.

## Demo script (follows the slides)
| # | Do this | Slide section |
|---|---------|---------------|
| 1 | Open `PlanController`: no repository, no EF, only `_planService`. Compare with `PlanService` | 01 Service Layer |
| 2 | `/Plan`: click **Deactivate** on Premium -> red "Plan deactivated"... F5 safe. View source: the button is inside a `<form method=post>` with `__RequestVerificationToken` | 02 Plan Activate |
| 3 | Standard Plan is inactive: only **Activate** shows. Try `/Plan/Edit/2` and Save -> "inactive plan can't be edited" (service returns `false`) | 01 bool?/null contract |
| 4 | `/Member/Create`: type a bad email / leave fields empty -> messages appear **instantly**, Network tab shows **no request** | 03 Client validation |
| 5 | Inspect an input: `data-val="true" data-val-range=...` (unobtrusive attributes). Turn JS off / delete the script -> server still rejects (ModelState) | 03 Both gates |
| 6 | Future date of birth: only the server catches it (IValidatableObject has no client twin) | 03 Server = real protection |
| 7 | `/Member`: list + search box, avatar, eye/pencil/trash icons | 04 Member Index |
| 8 | Click the eye on Mohamed: formatted date, one-line address, dark "Current membership" card. `/Member/Details/99` -> back to Index with error toast | 04 Details |
| 9 | Open `MappingProfile.cs` next to `MemberDetailsViewModel`: same-name properties automatic, ForMember for the rest | 05 AutoMapper |
| 10 | Create a member with an email that already exists -> form again + "already used" (service returned `false`) | 06 Create (2 gates) |
| 11 | Create a valid member -> Index + green toast, F5 does not duplicate (PRG) | 06 Create |
| 12 | Edit a member: Name / DOB / Gender read-only. In DevTools change the Name input and Save -> name is unchanged (mapper Ignore) | 07 Update |
| 13 | Run `Update_MapsOntoExistingEntity_...` test: Photo / DOB / CreatedAt survive `Map(model, member)` | 07 Why map onto existing |
| 14 | Delete Omar (no membership): confirm page -> Delete (POST). Try Mohamed (active) or Salma (upcoming) -> red callout; submit anyway -> red toast, member kept | 07 Delete + business rule |
| 15 | `dotnet test`: fake service for the controller, fake repository for the service | Before vs After table |

## Things added by me (not literally on the slides)
- Rule "an inactive plan can't be edited" (gives `UpdatePlan` a real `false` case).
- Member status also has "Expired" (slides only show Active / Upcoming).
- Delete rule: blocked while the membership is Active **or Upcoming** (matches the Delete page text). Expired memberships don't block.
- Not built: the Trainer module — it is the students' Session Task.

## Front end
Your files: `wwwroot/css/route.css`, `bootstrap-icons.min.css` (+ `fonts/`), `wwwroot/js/site.js`, `wwwroot/images/default-avatar.png`.
The Member views are yours (with `@model` lines added). `site.js` handles toasts, the member search box and the mobile menu.
`asp-controller="Membership"` buttons (New membership / Give a membership) have no controller yet, so they render without a link until that module exists.

## Trainer module (from your Trainer HTML pages + business-rules image)
| Rule | Where it is enforced |
|------|----------------------|
| Trainer must be at least 16 years old | `CreateTrainerViewModel.Validate` -> ModelState (message under Date of Birth) |
| Email unique / Phone unique across trainers | `TrainerService.CreateTrainer` (+ unique DB indexes) |
| Hire Date set automatically on create | `TrainerService.CreateTrainer` (not on the form) |
| Update: trainer must exist | `UpdateTrainer` returns `null` -> redirect + red toast |
| Update: email/phone unique ignoring myself | `EmailExists(email, excludeId: id)` |
| Updated At set automatically on every update | `TrainerService.UpdateTrainer` |
| Delete: trainer must exist | `DeleteTrainer` returns `null` |
| Delete: any session (past or future) blocks it | `trainer.Sessions.Any()` -> `false` -> red toast (also FK `Restrict` in the DB) |
| List all trainers / details by id (missing id -> nothing) | `GetAllTrainers`, `GetTrainerDetails` returns `null` |

Try it: `/Trainer` -> delete **Ahmed Ali** (has a past and an upcoming session) -> refused. Delete **Nour Elsayed** -> works.
Create a trainer born less than 16 years ago -> error under Date of Birth. Reuse `ahmed.ali@gym.com` -> "already used".
The "Sessions" row on the details page shows a count; the Sessions module itself is not built yet (only a minimal `Session` entity exists for the delete rule).
