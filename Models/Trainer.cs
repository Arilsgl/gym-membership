using System.ComponentModel.DataAnnotations;

namespace GymMembership.Models;

public class Trainer
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [Required, StringLength(100)]
    public string Specialization { get; set; } = "";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public List<Member> Members { get; set; } = new();
}
