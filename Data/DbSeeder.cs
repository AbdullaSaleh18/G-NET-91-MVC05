using GymDemo.Models;

namespace GymDemo.Data;

public static class DbSeeder
{
    public static void Seed(GymDbContext db)
    {
        SeedMembers(db);
        SeedTrainers(db);
    }

    // 3 members -> one ACTIVE, one UPCOMING, one with no membership.
    private static void SeedMembers(GymDbContext db)
    {
        if (db.Members.Any()) return;
        var today = DateTime.Today;

        var mohamed = new Member
        {
            Name = "Mohamed Ahmed", Email = "Mohamed@gmail.com", Phone = "01512345678",
            DateOfBirth = new DateOnly(1998, 12, 31), Gender = Gender.Male,
            Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" },
            CreatedAt = DateTime.UtcNow
        };
        mohamed.MemberSubscriptions.Add(new MemberSubscription
        { PlanId = 2, StartDate = today.AddDays(-10), EndDate = today.AddDays(50) });

        var omar = new Member
        {
            Name = "Omar Osama", Email = "Omar@gmail.com", Phone = "01512345456",
            DateOfBirth = new DateOnly(1998, 4, 12), Gender = Gender.Male,
            Address = new Address { BuildingNumber = "12", Street = "Tahrir St", City = "Cairo" },
            CreatedAt = DateTime.UtcNow
        };

        var salma = new Member
        {
            Name = "Salma Yasser", Email = "Salma@gmail.com", Phone = "01212344446",
            DateOfBirth = new DateOnly(2001, 6, 20), Gender = Gender.Female,
            Address = new Address { BuildingNumber = "7", Street = "Nasr Road", City = "Alexandria" },
            CreatedAt = DateTime.UtcNow
        };
        salma.MemberSubscriptions.Add(new MemberSubscription
        { PlanId = 3, StartDate = today.AddDays(5), EndDate = today.AddDays(95) });

        db.Members.AddRange(mohamed, omar, salma);
        db.SaveChanges();
    }

    // 6 trainers. Ahmed Ali has sessions (past + upcoming) -> he can't be deleted; the others can.
    private static void SeedTrainers(GymDbContext db)
    {
        if (db.Trainers.Any()) return;
        var now = DateTime.Now;

        Trainer T(string name, string email, string phone, DateOnly dob, Gender g, Specialty sp,
                  DateOnly hired, string no, string street, string city) => new()
        {
            Name = name, Email = email, Phone = phone, DateOfBirth = dob, Gender = g, Specialties = sp,
            HireDate = hired, CreatedAt = DateTime.UtcNow,
            Address = new Address { BuildingNumber = no, Street = street, City = city }
        };

        var ahmed = T("Ahmed Ali", "ahmed.ali@gym.com", "01012345678", new DateOnly(1990, 3, 14), Gender.Male,
                      Specialty.StrengthTraining, new DateOnly(2023, 2, 1), "12", "Tahrir St", "Giza");
        ahmed.Sessions.Add(new Session { Title = "Strength Basics", StartTime = now.AddDays(-7), EndTime = now.AddDays(-7).AddHours(1) });
        ahmed.Sessions.Add(new Session { Title = "Strength Advanced", StartTime = now.AddDays(3), EndTime = now.AddDays(3).AddHours(1) });

        db.Trainers.AddRange(
            ahmed,
            T("Sara Mahmoud", "sara.mahmoud@gym.com", "01123456789", new DateOnly(1993, 7, 2), Gender.Female,
              Specialty.Yoga, new DateOnly(2023, 6, 15), "45", "Abbas El Akkad", "Cairo"),
            T("Omar Hassan", "omar.hassan@gym.com", "01234567890", new DateOnly(1991, 11, 25), Gender.Male,
              Specialty.CrossFit, new DateOnly(2024, 1, 10), "8", "Road 9", "Cairo"),
            T("Mona Khaled", "mona.khaled@gym.com", "01098765432", new DateOnly(1995, 1, 30), Gender.Female,
              Specialty.Pilates, new DateOnly(2024, 4, 5), "22", "El Merghany St", "Cairo"),
            T("Youssef Samir", "youssef.samir@gym.com", "01187654321", new DateOnly(1989, 9, 9), Gender.Male,
              Specialty.Boxing, new DateOnly(2022, 10, 20), "5", "Syria St", "Giza"),
            T("Nour Elsayed", "nour.elsayed@gym.com", "01276543210", new DateOnly(1997, 5, 18), Gender.Female,
              Specialty.Cardio, new DateOnly(2025, 3, 1), "17", "Fouad St", "Alexandria"));
        db.SaveChanges();
    }
}
