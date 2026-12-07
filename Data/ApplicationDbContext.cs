using Microsoft.EntityFrameworkCore;
using GymMembership.Models;

namespace GymMembership.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MembershipPlan>(e =>
        {
            e.HasIndex(p => p.Name).IsUnique();
            e.Property(p => p.Price).HasPrecision(12, 2);
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.HasIndex(m => m.MemberCode).IsUnique();
            e.HasOne(m => m.Plan).WithMany(p => p.Members)
                .HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Trainer).WithMany(t => t.Members)
                .HasForeignKey(m => m.TrainerId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(12, 2);
            e.HasOne(p => p.Member).WithMany(m => m.Payments)
                .HasForeignKey(p => p.MemberId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Plan).WithMany()
                .HasForeignKey(p => p.PlanId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
