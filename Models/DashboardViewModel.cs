namespace GymMembership.Models;

public class DashboardViewModel
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ExpiredMembers { get; set; }
    public int TrainerCount { get; set; }
    public int PlanCount { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public List<Member> ExpiringSoon { get; set; } = new();
    public List<Payment> RecentPayments { get; set; } = new();
}
