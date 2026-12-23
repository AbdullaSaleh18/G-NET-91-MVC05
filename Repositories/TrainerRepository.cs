using GymDemo.Data;
using GymDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _dbContext;
    public TrainerRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public IEnumerable<Trainer> GetAll() => _dbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToList();

    public Trainer? GetById(int id) => _dbContext.Trainers.Include(t => t.Sessions).FirstOrDefault(t => t.Id == id);

    public void Add(Trainer trainer) { _dbContext.Trainers.Add(trainer); _dbContext.SaveChanges(); }
    public void Update(Trainer trainer) { _dbContext.Trainers.Update(trainer); _dbContext.SaveChanges(); }
    public void Delete(Trainer trainer) { _dbContext.Trainers.Remove(trainer); _dbContext.SaveChanges(); }

    public bool EmailExists(string email, int? excludeId = null)
        => _dbContext.Trainers.Any(t => t.Email == email && (excludeId == null || t.Id != excludeId));

    public bool PhoneExists(string phone, int? excludeId = null)
        => _dbContext.Trainers.Any(t => t.Phone == phone && (excludeId == null || t.Id != excludeId));
}
