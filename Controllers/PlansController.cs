using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Controllers;

public class PlansController : Controller
{
    private readonly ApplicationDbContext _db;
    public PlansController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var items = await _db.MembershipPlans.AsNoTracking().OrderBy(p => p.Price).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new MembershipPlan { DurationMonths = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,DurationMonths,Price,Description")] MembershipPlan model)
    {
        if (await _db.MembershipPlans.AnyAsync(p => p.Name == model.Name && p.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "A plan with this name already exists.");
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return View(model);
        }

        _db.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Plan added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.MembershipPlans.FindAsync(id);
        if (model is null) return NotFound();
        await LoadLookupsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DurationMonths,Price,Description")] MembershipPlan model)
    {
        if (id != model.Id) return NotFound();
        if (await _db.MembershipPlans.AnyAsync(p => p.Name == model.Name && p.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "A plan with this name already exists.");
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
            if (!await _db.MembershipPlans.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Plan updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.MembershipPlans.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _db.MembershipPlans.FindAsync(id);
        if (model is null) return RedirectToAction(nameof(Index));
        try
        {
            _db.MembershipPlans.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Plan deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "This plan is used by members or payments and cannot be deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync()
    {
        await Task.CompletedTask;
    }
}
