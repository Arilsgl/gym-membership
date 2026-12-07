using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var total = await _db.Members.CountAsync();
        var active = await _db.Members.CountAsync(m => m.ExpiryDate >= today);

        var vm = new DashboardViewModel
        {
            TotalMembers = total,
            ActiveMembers = active,
            ExpiredMembers = total - active,
            TrainerCount = await _db.Trainers.CountAsync(t => t.IsActive),
            PlanCount = await _db.MembershipPlans.CountAsync(),
            RevenueThisMonth = await _db.Payments
                .Where(p => p.PaymentDate >= monthStart)
                .SumAsync(p => p.Amount),
            ExpiringSoon = await _db.Members.AsNoTracking().Include(m => m.Plan)
                .Where(m => m.ExpiryDate >= today && m.ExpiryDate <= today.AddDays(7))
                .OrderBy(m => m.ExpiryDate).ToListAsync(),
            RecentPayments = await _db.Payments.AsNoTracking()
                .Include(p => p.Member).Include(p => p.Plan)
                .OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.Id)
                .Take(5).ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Error() => View();
}
