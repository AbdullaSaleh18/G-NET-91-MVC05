using GymDemo.Data;
using GymDemo.Models;

namespace GymDemo.Repositories;

// The "plug": all EF Core code for Plans lives here — the S in SOLID.
public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    // No "new GymDbContext()" — the DI container injects it and disposes it.
    public PlanRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public IEnumerable<Plan> GetAll() => _dbContext.Plans.ToList();

    public Plan? GetById(int id) => _dbContext.Plans.Find(id);

    public void Update(Plan plan)
    {
        _dbContext.Plans.Update(plan);
        _dbContext.SaveChanges();
    }
}
