using System.ComponentModel.DataAnnotations;

namespace GymMembership.Dtos;

public class MemberDto
{
    public string MemberCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Gender { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public DateTime JoinDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string PlanName { get; set; } = "";
    public string? TrainerName { get; set; }
    public bool IsActive { get; set; }
}

public class MemberWriteRequest
{
    [Required, StringLength(20)]
    public string MemberCode { get; set; } = "";

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, StringLength(10)]
    public string Gender { get; set; } = "";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue)]
    public int PlanId { get; set; }

    public int? TrainerId { get; set; }
}
