using System.ComponentModel.DataAnnotations;

namespace GymMembership.Models;

public class MembershipPlan
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Plan name")]
    public string Name { get; set; } = "";

    [Range(1, 36)]
    [Display(Name = "Duration (months)")]
    public int DurationMonths { get; set; } = 1;

    [Range(0, 100000000)]
    [Display(Name = "Price (Rp)")]
    public decimal Price { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    public List<Member> Members { get; set; } = new();
}
