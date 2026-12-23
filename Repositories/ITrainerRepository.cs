using GymDemo.Models;

namespace GymDemo.Repositories;

public interface ITrainerRepository
{
    IEnumerable<Trainer> GetAll();
    Trainer? GetById(int id);                      // includes Sessions (needed for the delete rule)
    void Add(Trainer trainer);
    void Update(Trainer trainer);
    void Delete(Trainer trainer);
    bool EmailExists(string email, int? excludeId = null);
    bool PhoneExists(string phone, int? excludeId = null);
}
