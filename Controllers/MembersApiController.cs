using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using GymMembership.Data;
using GymMembership.Dtos;
using GymMembership.Models;

namespace GymMembership.Controllers;

[ApiController]
[Route("api/members")]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public MembersApiController(ApplicationDbContext db) => _db = db;

    private static readonly Expression<Func<Member, MemberDto>> ToDto = m => new MemberDto
    {
        MemberCode = m.MemberCode,
        FullName = m.FullName,
        Gender = m.Gender,
        Phone = m.Phone,
        Email = m.Email,
        JoinDate = m.JoinDate,
        ExpiryDate = m.ExpiryDate,
        PlanName = m.Plan != null ? m.Plan.Name : "",
        TrainerName = m.Trainer != null ? m.Trainer.Name : null,
        IsActive = m.ExpiryDate >= DateTime.Today
    };

    // GET /api/members
    [HttpGet]
    public async Task<ActionResult<List<MemberDto>>> GetAll() =>
        Ok(await _db.Members.AsNoTracking().OrderBy(m => m.MemberCode).Select(ToDto).ToListAsync());

    // GET /api/members/{code}
    [HttpGet("{code}")]
    public async Task<ActionResult<MemberDto>> GetByCode(string code)
    {
        var dto = await _db.Members.AsNoTracking().Where(m => m.MemberCode == code)
            .Select(ToDto).FirstOrDefaultAsync();
        return dto is null ? NotFound(new { message = "Member not found." }) : Ok(dto);
    }

    // POST /api/members
    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(MemberWriteRequest request)
    {
        if (await _db.Members.AnyAsync(m => m.MemberCode == request.MemberCode))
            return Conflict(new { message = "Member code already exists." });

        var plan = await _db.MembershipPlans.FindAsync(request.PlanId);
        if (plan is null) return BadRequest(new { message = "Plan not found." });
        if (request.TrainerId is not null && !await _db.Trainers.AnyAsync(t => t.Id == request.TrainerId))
            return BadRequest(new { message = "Trainer not found." });

        var join = request.JoinDate.Date;
        var member = new Member
        {
            MemberCode = request.MemberCode,
            FullName = request.FullName,
            Gender = request.Gender,
            Phone = request.Phone,
            Email = request.Email,
            JoinDate = join,
            ExpiryDate = join.AddMonths(plan.DurationMonths),
            PlanId = plan.Id,
            TrainerId = request.TrainerId
        };
        member.Payments.Add(new Payment
        {
            PlanId = plan.Id, Amount = plan.Price, PaymentDate = join,
            Method = "Cash", Notes = "Initial registration (API)"
        });
        _db.Members.Add(member);

        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Member code already exists." });
        }

        var dto = await _db.Members.AsNoTracking().Where(m => m.Id == member.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(GetByCode), new { code = member.MemberCode }, dto);
    }

    // PUT /api/members/{code}   (does not change code or expiry date)
    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, MemberWriteRequest request)
    {
        if (code != request.MemberCode)
            return BadRequest(new { message = "Route code must match body memberCode." });

        var member = await _db.Members.FirstOrDefaultAsync(m => m.MemberCode == code);
        if (member is null) return NotFound(new { message = "Member not found." });

        if (!await _db.MembershipPlans.AnyAsync(p => p.Id == request.PlanId))
            return BadRequest(new { message = "Plan not found." });
        if (request.TrainerId is not null && !await _db.Trainers.AnyAsync(t => t.Id == request.TrainerId))
            return BadRequest(new { message = "Trainer not found." });

        member.FullName = request.FullName;
        member.Gender = request.Gender;
        member.Phone = request.Phone;
        member.Email = request.Email;
        member.PlanId = request.PlanId;
        member.TrainerId = request.TrainerId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/members/{code}
    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.MemberCode == code);
        if (member is null) return NotFound(new { message = "Member not found." });
        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
