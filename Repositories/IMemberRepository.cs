using GymDemo.Models;

namespace GymDemo.Repositories;

public interface IMemberRepository
{
    IEnumerable<Member> GetAll();
    Member? GetById(int id);                       // includes subscriptions + plan
    void Add(Member member);
    void Update(Member member);
    void Delete(Member member);
    bool EmailExists(string email, int? excludeId = null);
    bool PhoneExists(string phone, int? excludeId = null);
}
