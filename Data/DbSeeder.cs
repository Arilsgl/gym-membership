using Microsoft.EntityFrameworkCore;
using GymMembership.Models;

namespace GymMembership.Data;

public static class DbSeeder
{
    // Development-only sample data (fictional people).
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.MembershipPlans.AnyAsync()) return;

        var monthly = new MembershipPlan { Name = "Monthly", DurationMonths = 1, Price = 250000, Description = "Gym access for 1 month" };
        var quarterly = new MembershipPlan { Name = "Quarterly", DurationMonths = 3, Price = 650000, Description = "Gym access for 3 months" };
        var annual = new MembershipPlan { Name = "Annual", DurationMonths = 12, Price = 2200000, Description = "Gym access for 12 months, best value" };
        db.MembershipPlans.AddRange(monthly, quarterly, annual);

        var t1 = new Trainer { Name = "Andre Pratama", Specialization = "Strength & Conditioning", Phone = "081200000001" };
        var t2 = new Trainer { Name = "Maya Lestari", Specialization = "Yoga & Mobility", Phone = "081200000002" };
        var t3 = new Trainer { Name = "Rizky Hakim", Specialization = "Weight Loss", Phone = "081200000003" };
        db.Trainers.AddRange(t1, t2, t3);
        await db.SaveChangesAsync();

        var today = DateTime.Today;
        var people = new (string code, string name, string gender, MembershipPlan plan, Trainer? trainer, int joinedDaysAgo)[]
        {
            ("GYM-0001", "Michael Anderson", "Male",   monthly,   t1, 10),
            ("GYM-0002", "Sarah Johnson",    "Female", quarterly, t2, 40),
            ("GYM-0003", "Daniel Wilson",    "Male",   annual,    t1, 120),
            ("GYM-0004", "Jessica Brown",    "Female", monthly,   t3, 45),
            ("GYM-0005", "Kevin Santoso",    "Male",   monthly,   null, 25),
        };

        foreach (var p in people)
        {
            var join = today.AddDays(-p.joinedDaysAgo);
            var member = new Member
            {
                MemberCode = p.code,
                FullName = p.name,
                Gender = p.gender,
                Phone = "0813" + p.code[^4..] + "000",
                Email = p.name.ToLower().Replace(" ", ".") + "@example.com",
                JoinDate = join,
                ExpiryDate = join.AddMonths(p.plan.DurationMonths),
                PlanId = p.plan.Id,
                TrainerId = p.trainer?.Id
            };
            member.Payments.Add(new Payment
            {
                PlanId = p.plan.Id,
                Amount = p.plan.Price,
                PaymentDate = join,
                Method = "Cash",
                Notes = "Initial registration"
            });
            db.Members.Add(member);
        }
        await db.SaveChangesAsync();
    }
}
