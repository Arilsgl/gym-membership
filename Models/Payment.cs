using System.ComponentModel.DataAnnotations;

namespace GymMembership.Models;

public class Payment
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a plan.")]
    [Display(Name = "Plan")]
    public int PlanId { get; set; }
    public MembershipPlan? Plan { get; set; }

    [Range(0, 100000000)]
    [Display(Name = "Amount (Rp) - 0 = use plan price")]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Payment date")]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Required, StringLength(30)]
    public string Method { get; set; } = "Cash";

    [StringLength(255)]
    public string? Notes { get; set; }
}
