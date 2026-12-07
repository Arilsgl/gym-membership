using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Member code")]
    public string MemberCode { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, StringLength(10)]
    public string Gender { get; set; } = "Male";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Join date")]
    public DateTime JoinDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Expiry date")]
    public DateTime ExpiryDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Select a membership plan.")]
    [Display(Name = "Membership plan")]
    public int PlanId { get; set; }
    public MembershipPlan? Plan { get; set; }

    [Display(Name = "Trainer")]
    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }

    public List<Payment> Payments { get; set; } = new();

    [NotMapped]
    public bool IsActive => ExpiryDate.Date >= DateTime.Today;
}
