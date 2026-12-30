
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin,Proprietaire,Locataire")]
public class DemandesLocationController : Controller
{
    private readonly ApplicationDbContext _context;

    public DemandesLocationController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DEMANDELOCATIONS
    public async Task<IActionResult> Index()
    {
        var demandes = _context.DemandesLocation.Where(d => User.IsInRole("Admin") ||
            (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId));
        return View(await demandes.ToListAsync());
    }

    // GET: DEMANDELOCATIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demandelocation = await _context.DemandesLocation
            .Where(d => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(m => m.Id == id);
        if (demandelocation == null)
        {
            return NotFound();
        }

        return View(demandelocation);
    }

    // GET: DEMANDELOCATIONS/Create
    [Authorize(Roles = "Locataire")]
    public async Task<IActionResult> Create()
    {
        await LoadAnnoncesAsync();
        return View();
    }

    [Authorize(Roles = "Locataire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Message,AnnonceId")] DemandeLocation demandelocation)
    {
        if (!await _context.Annonces.AnyAsync(a => a.Id == demandelocation.AnnonceId))
        {
            ModelState.AddModelError(nameof(demandelocation.AnnonceId), "Sélectionnez une annonce existante.");
        }

        if (ModelState.IsValid)
        {
            demandelocation.UtilisateurId = CurrentUserId;
            demandelocation.DateDemande = DateTime.Now;
            demandelocation.Statut = "En attente";
            _context.DemandesLocation.Add(demandelocation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadAnnoncesAsync();
        return View(demandelocation);
    }

    // GET: DEMANDELOCATIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demandelocation = await _context.DemandesLocation
            .Where(d => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(d => d.Id == id);
        if (demandelocation == null)
        {
            return NotFound();
        }
        return View(demandelocation);
    }

    // POST: DEMANDELOCATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Statut,Message")] DemandeLocation demandelocation)
    {
        if (id != demandelocation.Id)
        {
            return NotFound();
        }

        var existing = await _context.DemandesLocation
            .Where(d => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(d => d.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existing.Message = demandelocation.Message;
            if (User.IsInRole("Admin") || User.IsInRole("Proprietaire"))
            {
                existing.Statut = demandelocation.Statut;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(existing);
    }

    // GET: DEMANDELOCATIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var demandelocation = await _context.DemandesLocation
            .Where(d => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(m => m.Id == id);
        if (demandelocation == null)
        {
            return NotFound();
        }

        return View(demandelocation);
    }

    // POST: DEMANDELOCATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var demandelocation = await _context.DemandesLocation
            .Where(d => User.IsInRole("Admin") ||
                (User.IsInRole("Proprietaire") ? d.Annonce.BienImmobilier.UtilisateurId == CurrentUserId : d.UtilisateurId == CurrentUserId))
            .FirstOrDefaultAsync(d => d.Id == id);
        if (demandelocation == null)
        {
            return NotFound();
        }

        _context.DemandesLocation.Remove(demandelocation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task LoadAnnoncesAsync()
    {
        ViewData["AnnonceId"] = new SelectList(await _context.Annonces.OrderBy(a => a.Titre).ToListAsync(), "Id", "Titre");
    }
}
