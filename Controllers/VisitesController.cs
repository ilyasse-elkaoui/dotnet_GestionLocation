
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin,Proprietaire,Locataire")]
public class VisitesController : Controller
{
    private readonly ApplicationDbContext _context;

    public VisitesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VISITES
    public async Task<IActionResult> Index()
    {
        var visites = _context.Visites.Where(v => User.IsInRole("Admin") ||
            (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId));
        return View(await visites.ToListAsync());
    }

    // GET: VISITES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visite = await _context.Visites
            .Where(v => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(m => m.Id == id);
        if (visite == null)
        {
            return NotFound();
        }

        return View(visite);
    }

    // GET: VISITES/Create
    [Authorize(Roles = "Locataire,Proprietaire")]
    public async Task<IActionResult> Create()
    {
        await LoadDemandesAsync();
        return View();
    }

    [Authorize(Roles = "Locataire,Proprietaire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateVisite,Commentaire,DemandeLocationId")] Visite visite)
    {
        var demandeExists = await _context.DemandesLocation.AnyAsync(d => d.Id == visite.DemandeLocationId &&
            (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId));
        if (!demandeExists)
        {
            ModelState.AddModelError(nameof(visite.DemandeLocationId), "Sélectionnez une demande qui vous appartient.");
        }

        if (ModelState.IsValid)
        {
            visite.Statut = "Planifiée";
            _context.Visites.Add(visite);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadDemandesAsync();
        return View(visite);
    }

    // GET: VISITES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visite = await _context.Visites
            .Where(v => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(v => v.Id == id);
        if (visite == null)
        {
            return NotFound();
        }
        return View(visite);
    }

    // POST: VISITES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,DateVisite,Statut,Commentaire")] Visite visite)
    {
        if (id != visite.Id)
        {
            return NotFound();
        }

        var existing = await _context.Visites
            .Where(v => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(v => v.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existing.DateVisite = visite.DateVisite;
            existing.Commentaire = visite.Commentaire;
            if (User.IsInRole("Admin") || User.IsInRole("Proprietaire"))
            {
                existing.Statut = visite.Statut;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(existing);
    }

    // GET: VISITES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visite = await _context.Visites
            .Where(v => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(m => m.Id == id);
        if (visite == null)
        {
            return NotFound();
        }

        return View(visite);
    }

    // POST: VISITES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var visite = await _context.Visites
            .Where(v => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? v.DemandeLocation.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : v.DemandeLocation.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(v => v.Id == id);
        if (visite == null)
        {
            return NotFound();
        }

        _context.Visites.Remove(visite);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task LoadDemandesAsync()
    {
        var demandes = _context.DemandesLocation.Where(d => User.IsInRole("Proprietaire")
            ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId
            : d.UtilisateurId == CurrentUserId);
        ViewData["DemandeLocationId"] = new SelectList(await demandes.OrderByDescending(d => d.DateDemande).ToListAsync(), "Id", "Id");
    }
}
