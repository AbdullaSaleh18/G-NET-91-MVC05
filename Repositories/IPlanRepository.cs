using GymDemo.Models;

namespace GymDemo.Repositories;

// The CONTRACT (the "socket"). The controller depends on this — the D in SOLID.
public interface IPlanRepository
{
    IEnumerable<Plan> GetAll();
    Plan? GetById(int id);   // null when not found
    void Update(Plan plan);  // saves changes
}
