using GymDemo.Data;
using GymDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;
    public MemberRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public IEnumerable<Member> GetAll() => _dbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToList();

    public Member? GetById(int id) => _dbContext.Members
        .Include(m => m.MemberSubscriptions).ThenInclude(s => s.Plan)
        .FirstOrDefault(m => m.Id == id);

    public void Add(Member member)
    {
        _dbContext.Members.Add(member);
        _dbContext.SaveChanges();
    }

    public void Update(Member member)
    {
        _dbContext.Members.Update(member);
        _dbContext.SaveChanges();
    }

    public void Delete(Member member)
    {
        _dbContext.Members.Remove(member);
        _dbContext.SaveChanges();
    }

    public bool EmailExists(string email, int? excludeId = null)
        => _dbContext.Members.Any(m => m.Email == email && (excludeId == null || m.Id != excludeId));

    public bool PhoneExists(string phone, int? excludeId = null)
        => _dbContext.Members.Any(m => m.Phone == phone && (excludeId == null || m.Id != excludeId));
}
