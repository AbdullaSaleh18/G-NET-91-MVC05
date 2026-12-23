using GymDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Data;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MemberSubscription> MemberSubscriptions => Set<MemberSubscription>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>().Property(p => p.Price).HasPrecision(10, 2);

        modelBuilder.Entity<Member>(e =>
        {
            e.OwnsOne(m => m.Address);
            e.Property(m => m.Name).HasMaxLength(50);
            e.Property(m => m.Email).HasMaxLength(100);
            e.Property(m => m.Phone).HasMaxLength(20);
            e.HasIndex(m => m.Email).IsUnique();   // last line of defence for "unique email"
            e.HasIndex(m => m.Phone).IsUnique();
        });

        modelBuilder.Entity<MemberSubscription>()
            .HasOne(s => s.Plan).WithMany().HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trainer>(e =>
        {
            e.OwnsOne(t => t.Address);
            e.Property(t => t.Name).HasMaxLength(50);
            e.Property(t => t.Email).HasMaxLength(100);
            e.Property(t => t.Phone).HasMaxLength(20);
            e.HasIndex(t => t.Email).IsUnique();   // unique across all trainers
            e.HasIndex(t => t.Phone).IsUnique();
            // a trainer with sessions can't be removed -> also enforced by the database
            e.HasMany(t => t.Sessions).WithOne(x => x.Trainer).HasForeignKey(x => x.TrainerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        var created = new DateTime(2026, 1, 1);
        modelBuilder.Entity<Plan>().HasData(
            new Plan { Id = 1, Name = "Basic Plan",    Description = "Access to gym equipment during staffed hours",        DurationDays = 30, Price = 300m, IsActive = true,  CreatedAt = created },
            new Plan { Id = 2, Name = "Standard Plan", Description = "Includes gym equipment and 2 group classes per week", DurationDays = 60, Price = 500m, IsActive = false, CreatedAt = created },
            new Plan { Id = 3, Name = "Premium Plan",  Description = "Unlimited access to equipment, classes, and sauna",   DurationDays = 90, Price = 900m, IsActive = true,  CreatedAt = created });
    }
}
