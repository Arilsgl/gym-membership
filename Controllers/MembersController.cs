using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Controllers;

public class MembersController : Controller
{
    private readonly ApplicationDbContext _db;
    public MembersController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Members.AsNoTracking().Include(m => m.Plan).Include(m => m.Trainer).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(m => m.FullName.Contains(q) || m.MemberCode.Contains(q));
        ViewBag.Q = q;
        return View(await query.OrderBy(m => m.FullName).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new Member { JoinDate = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MemberCode,FullName,Gender,Phone,Email,JoinDate,PlanId,TrainerId")] Member model)
    {
        if (await _db.Members.AnyAsync(m => m.MemberCode == model.MemberCode && m.Id != model.Id))
            ModelState.AddModelError(nameof(model.MemberCode), "This member code is already used.");
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return View(model);
        }
        var plan = await _db.MembershipPlans.FindAsync(model.PlanId);
        if (plan is null)
        {
            ModelState.AddModelError(nameof(model.PlanId), "Plan not found.");
            await LoadLookupsAsync();
            return View(model);
        }
        model.JoinDate = model.JoinDate.Date;
        model.ExpiryDate = model.JoinDate.AddMonths(plan.DurationMonths);
        model.Payments.Add(new Payment
        {
            PlanId = plan.Id,
            Amount = plan.Price,
            PaymentDate = model.JoinDate,
            Method = "Cash",
            Notes = "Initial registration"
        });
        _db.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Member added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Members.FindAsync(id);
        if (model is null) return NotFound();
        await LoadLookupsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MemberCode,FullName,Gender,Phone,Email,JoinDate,PlanId,TrainerId,ExpiryDate")] Member model)
    {
        if (id != model.Id) return NotFound();
        if (await _db.Members.AnyAsync(m => m.MemberCode == model.MemberCode && m.Id != model.Id))
            ModelState.AddModelError(nameof(model.MemberCode), "This member code is already used.");
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return View(model);
        }
        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Members.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Member updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Members.AsNoTracking().Include(m => m.Plan).FirstOrDefaultAsync(e => e.Id == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _db.Members.FindAsync(id);
        if (model is null) return RedirectToAction(nameof(Index));
        try
        {
            _db.Members.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Member deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Could not delete this member.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync()
    {
        ViewBag.Plans = new SelectList(await _db.MembershipPlans.AsNoTracking().OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
        ViewBag.Trainers = new SelectList(await _db.Trainers.AsNoTracking().Where(t => t.IsActive).OrderBy(t => t.Name).ToListAsync(), "Id", "Name");
    }
}
