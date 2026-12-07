using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Controllers;

public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _db;
    public PaymentsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var items = await _db.Payments.AsNoTracking().Include(p => p.Member).Include(p => p.Plan)
            .OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.Id).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new Payment { PaymentDate = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MemberId,PlanId,Amount,PaymentDate,Method,Notes")] Payment model)
    {

        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return View(model);
        }
        var member = await _db.Members.FindAsync(model.MemberId);
        var plan = await _db.MembershipPlans.FindAsync(model.PlanId);
        if (member is null || plan is null)
        {
            ModelState.AddModelError(string.Empty, "Member or plan not found.");
            await LoadLookupsAsync();
            return View(model);
        }
        model.PaymentDate = model.PaymentDate.Date;
        if (model.Amount <= 0) model.Amount = plan.Price;
        // A new payment extends the membership: from the current expiry date, or from today if already expired.
        var start = member.ExpiryDate.Date > model.PaymentDate ? member.ExpiryDate.Date : model.PaymentDate;
        member.ExpiryDate = start.AddMonths(plan.DurationMonths);
        member.PlanId = plan.Id;
        _db.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Payment added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Payments.FindAsync(id);
        if (model is null) return NotFound();
        await LoadLookupsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MemberId,PlanId,Amount,PaymentDate,Method,Notes")] Payment model)
    {
        if (id != model.Id) return NotFound();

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
            if (!await _db.Payments.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Payment updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Payments.AsNoTracking().Include(p => p.Member).Include(p => p.Plan).FirstOrDefaultAsync(e => e.Id == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _db.Payments.FindAsync(id);
        if (model is null) return RedirectToAction(nameof(Index));
        try
        {
            _db.Payments.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Payment deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Could not delete this payment.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync()
    {
        var members = await _db.Members.AsNoTracking().OrderBy(m => m.FullName)
            .Select(m => new { m.Id, Text = m.MemberCode + " - " + m.FullName }).ToListAsync();
        ViewBag.Members = new SelectList(members, "Id", "Text");
        ViewBag.Plans = new SelectList(await _db.MembershipPlans.AsNoTracking().OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
    }
}
