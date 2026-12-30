
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin,Proprietaire")]
public class BienImmobiliersController : Controller
{
    private readonly ApplicationDbContext _context;

    public BienImmobiliersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BIENIMMOBILIERS
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.BiensImmobiliers.ToListAsync());
    }

    // GET: BIENIMMOBILIERS/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bienimmobilier = await _context.BiensImmobiliers
            .FirstOrDefaultAsync(m => m.Id == id);
        if (bienimmobilier == null)
        {
            return NotFound();
        }

        return View(bienimmobilier);
    }

    // GET: BIENIMMOBILIERS/Create
    public async Task<IActionResult> Create()
    {
        await LoadSelectionsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titre,Adresse,Ville,Surface,NombreChambres,Description,Disponible,UtilisateurId,TypeBienId")] BienImmobilier bienimmobilier)
    {
        if (!User.IsInRole("Admin"))
        {
            bienimmobilier.UtilisateurId = CurrentUserId;
        }

        if (!await _context.TypesBiens.AnyAsync(t => t.Id == bienimmobilier.TypeBienId))
        {
            ModelState.AddModelError(nameof(bienimmobilier.TypeBienId), "Sélectionnez un type de bien existant.");
        }
        if (!await _context.Utilisateurs.AnyAsync(u => u.Id == bienimmobilier.UtilisateurId && u.Role == "Proprietaire"))
        {
            ModelState.AddModelError(nameof(bienimmobilier.UtilisateurId), "Sélectionnez un propriétaire existant.");
        }

        if (ModelState.IsValid)
        {
            _context.BiensImmobiliers.Add(bienimmobilier);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadSelectionsAsync();
        return View(bienimmobilier);
    }

    // GET: BIENIMMOBILIERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bienimmobilier = await _context.BiensImmobiliers.FindAsync(id);
        if (bienimmobilier == null || (!User.IsInRole("Admin") && bienimmobilier.UtilisateurId != CurrentUserId))
        {
            return NotFound();
        }
        await LoadSelectionsAsync();
        return View(bienimmobilier);
    }

    // POST: BIENIMMOBILIERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Titre,Adresse,Ville,Surface,NombreChambres,Description,Disponible,UtilisateurId,TypeBienId")] BienImmobilier bienimmobilier)
    {
        if (id != bienimmobilier.Id)
        {
            return NotFound();
        }

        var existing = await _context.BiensImmobiliers.FindAsync(id);
        if (existing == null || (!User.IsInRole("Admin") && existing.UtilisateurId != CurrentUserId))
        {
            return NotFound();
        }

        if (!await _context.TypesBiens.AnyAsync(t => t.Id == bienimmobilier.TypeBienId))
        {
            ModelState.AddModelError(nameof(bienimmobilier.TypeBienId), "Sélectionnez un type de bien existant.");
        }

        if (ModelState.IsValid)
        {
            existing.Titre = bienimmobilier.Titre;
            existing.Adresse = bienimmobilier.Adresse;
            existing.Ville = bienimmobilier.Ville;
            existing.Surface = bienimmobilier.Surface;
            existing.NombreChambres = bienimmobilier.NombreChambres;
            existing.Description = bienimmobilier.Description;
            existing.Disponible = bienimmobilier.Disponible;
            existing.TypeBienId = bienimmobilier.TypeBienId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        bienimmobilier.UtilisateurId = existing.UtilisateurId;
        await LoadSelectionsAsync();
        return View(bienimmobilier);
    }

    // GET: BIENIMMOBILIERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bienimmobilier = await _context.BiensImmobiliers
            .FirstOrDefaultAsync(m => m.Id == id);
        if (bienimmobilier == null || (!User.IsInRole("Admin") && bienimmobilier.UtilisateurId != CurrentUserId))
        {
            return NotFound();
        }

        return View(bienimmobilier);
    }

    // POST: BIENIMMOBILIERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var bienimmobilier = await _context.BiensImmobiliers.FindAsync(id);
        if (bienimmobilier == null || (!User.IsInRole("Admin") && bienimmobilier.UtilisateurId != CurrentUserId))
        {
            return NotFound();
        }

        _context.BiensImmobiliers.Remove(bienimmobilier);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task LoadSelectionsAsync()
    {
        ViewData["TypeBienId"] = new SelectList(await _context.TypesBiens.OrderBy(t => t.Libelle).ToListAsync(), "Id", "Libelle");
        ViewData["UtilisateurId"] = new SelectList(await _context.Utilisateurs.Where(u => u.Role == "Proprietaire").OrderBy(u => u.Nom).ToListAsync(), "Id", "Email");
    }
}
