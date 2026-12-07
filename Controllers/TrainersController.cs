using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Controllers;

public class TrainersController : Controller
{
    private readonly ApplicationDbContext _db;
    public TrainersController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var items = await _db.Trainers.AsNoTracking().Include(t => t.Members).OrderBy(t => t.Name).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new Trainer { IsActive = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Specialization,Phone,IsActive")] Trainer model)
    {

        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync();
            return View(model);
        }

        _db.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Trainer added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Trainers.FindAsync(id);
        if (model is null) return NotFound();
        await LoadLookupsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Specialization,Phone,IsActive")] Trainer model)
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
            if (!await _db.Trainers.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Trainer updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var model = await _db.Trainers.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _db.Trainers.FindAsync(id);
        if (model is null) return RedirectToAction(nameof(Index));
        try
        {
            _db.Trainers.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Trainer deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Could not delete this trainer.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync()
    {
        await Task.CompletedTask;
    }
}
