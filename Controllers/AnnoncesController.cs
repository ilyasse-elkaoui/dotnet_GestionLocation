
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin,Proprietaire")]
public class AnnoncesController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnnoncesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ANNONCES
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Annonces.ToListAsync());
    }

    // GET: ANNONCES/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var annonce = await _context.Annonces
            .FirstOrDefaultAsync(m => m.Id == id);
        if (annonce == null)
        {
            return NotFound();
        }

        return View(annonce);
    }

    // GET: ANNONCES/Create
    public async Task<IActionResult> Create()
    {
        await LoadBiensAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titre,Description,PrixMensuel,BienImmobilierId")] Annonce annonce)
    {
        if (!await CanManageBienAsync(annonce.BienImmobilierId))
        {
            ModelState.AddModelError(nameof(annonce.BienImmobilierId), "Sélectionnez un de vos biens immobiliers.");
        }

        if (ModelState.IsValid)
        {
            annonce.DatePublication = DateTime.Now;
            annonce.Statut = "Active";
            _context.Annonces.Add(annonce);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadBiensAsync();
        return View(annonce);
    }

    // GET: ANNONCES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var annonce = await _context.Annonces
            .Where(a => User.IsInRole("Admin") || a.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (annonce == null)
        {
            return NotFound();
        }
        await LoadBiensAsync();
        return View(annonce);
    }

    // POST: ANNONCES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Titre,Description,PrixMensuel,Statut,BienImmobilierId")] Annonce annonce)
    {
        if (id != annonce.Id)
        {
            return NotFound();
        }

        var existing = await _context.Annonces
            .Where(a => User.IsInRole("Admin") || a.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (existing == null)
        {
            return NotFound();
        }
        if (!await CanManageBienAsync(annonce.BienImmobilierId))
        {
            ModelState.AddModelError(nameof(annonce.BienImmobilierId), "Sélectionnez un de vos biens immobiliers.");
        }

        if (ModelState.IsValid)
        {
            existing.Titre = annonce.Titre;
            existing.Description = annonce.Description;
            existing.PrixMensuel = annonce.PrixMensuel;
            existing.Statut = annonce.Statut;
            existing.BienImmobilierId = annonce.BienImmobilierId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        annonce.DatePublication = existing.DatePublication;
        await LoadBiensAsync();
        return View(annonce);
    }

    // GET: ANNONCES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var annonce = await _context.Annonces
            .Where(a => User.IsInRole("Admin") || a.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (annonce == null)
        {
            return NotFound();
        }

        return View(annonce);
    }

    // POST: ANNONCES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var annonce = await _context.Annonces
            .Where(a => User.IsInRole("Admin") || a.BienImmobilier.UtilisateurId == CurrentUserId)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (annonce == null)
        {
            return NotFound();
        }

        _context.Annonces.Remove(annonce);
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
