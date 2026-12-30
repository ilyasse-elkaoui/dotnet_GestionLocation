
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin,Proprietaire")]
public class PhotoBiensController : Controller
{
    private readonly ApplicationDbContext _context;

    public PhotoBiensController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PHOTOBIENS
    public async Task<IActionResult> Index()
    {
        var photos = _context.PhotosBiens.Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId);
        return View(await photos.ToListAsync());
    }

    // GET: PHOTOBIENS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var photobien = await _context.PhotosBiens
            .Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (photobien == null)
        {
            return NotFound();
        }

        return View(photobien);
    }

    // GET: PHOTOBIENS/Create
    public async Task<IActionResult> Create()
    {
        await LoadBiensAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Url,Description,BienImmobilierId")] PhotoBien photobien)
    {
        if (!await CanManageBienAsync(photobien.BienImmobilierId))
        {
            ModelState.AddModelError(nameof(photobien.BienImmobilierId), "Sélectionnez un de vos biens immobiliers.");
        }
        if (ModelState.IsValid)
        {
            _context.PhotosBiens.Add(photobien);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadBiensAsync();
        return View(photobien);
    }

    // GET: PHOTOBIENS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var photobien = await _context.PhotosBiens
            .Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (photobien == null)
        {
            return NotFound();
        }
        await LoadBiensAsync();
        return View(photobien);
    }

    // POST: PHOTOBIENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Url,Description,BienImmobilierId")] PhotoBien photobien)
    {
        if (id != photobien.Id)
        {
            return NotFound();
        }
        var existing = await _context.PhotosBiens
            .Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (existing == null)
        {
            return NotFound();
        }
        if (!await CanManageBienAsync(photobien.BienImmobilierId))
        {
            ModelState.AddModelError(nameof(photobien.BienImmobilierId), "Sélectionnez un de vos biens immobiliers.");
        }

        if (ModelState.IsValid)
        {
            existing.Url = photobien.Url;
            existing.Description = photobien.Description;
            existing.BienImmobilierId = photobien.BienImmobilierId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadBiensAsync();
        return View(photobien);
    }

    // GET: PHOTOBIENS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var photobien = await _context.PhotosBiens
            .Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (photobien == null)
        {
            return NotFound();
        }

        return View(photobien);
    }

    // POST: PHOTOBIENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var photobien = await _context.PhotosBiens
            .Where(p => User.IsInRole("Admin") || p.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (photobien == null)
        {
            return NotFound();
        }

        _context.PhotosBiens.Remove(photobien);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> CanManageBienAsync(int bienId)
    {
        return User.IsInRole("Admin") || await _context.BiensImmobiliers
            .AnyAsync(b => b.Id == bienId && b.UtilisateurId == CurrentUserId);
    }

    private async Task LoadBiensAsync()
    {
        var biens = _context.BiensImmobiliers.Where(b => User.IsInRole("Admin") || b.UtilisateurId == CurrentUserId);
        ViewData["BienImmobilierId"] = new SelectList(await biens.OrderBy(b => b.Titre).ToListAsync(), "Id", "Titre");
    }
}
