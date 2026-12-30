
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin")]
public class ContratsLocationController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContratsLocationController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CONTRATLOCATIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ContratsLocation.ToListAsync());
    }

    // GET: CONTRATLOCATIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contratlocation = await _context.ContratsLocation
            .FirstOrDefaultAsync(m => m.Id == id);
        if (contratlocation == null)
        {
            return NotFound();
        }

        return View(contratlocation);
    }

    // GET: CONTRATLOCATIONS/Create
    public async Task<IActionResult> Create()
    {
        await LoadDemandesAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateDebut,DateFin,LoyerMensuel,Caution,Statut,DemandeLocationId")] ContratLocation contratlocation)
    {
        if (!await _context.DemandesLocation.AnyAsync(d => d.Id == contratlocation.DemandeLocationId))
        {
            ModelState.AddModelError(nameof(contratlocation.DemandeLocationId), "Sélectionnez une demande existante.");
        }
        if (await _context.ContratsLocation.AnyAsync(c => c.DemandeLocationId == contratlocation.DemandeLocationId))
        {
            ModelState.AddModelError(nameof(contratlocation.DemandeLocationId), "Cette demande possède déjà un contrat.");
        }
        if (ModelState.IsValid)
        {
            _context.ContratsLocation.Add(contratlocation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadDemandesAsync();
        return View(contratlocation);
    }

    // GET: CONTRATLOCATIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contratlocation = await _context.ContratsLocation.FindAsync(id);
        if (contratlocation == null)
        {
            return NotFound();
        }
        await LoadDemandesAsync();
        return View(contratlocation);
    }

    // POST: CONTRATLOCATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,DateDebut,DateFin,LoyerMensuel,Caution,Statut,DemandeLocationId")] ContratLocation contratlocation)
    {
        if (id != contratlocation.Id || !await _context.ContratsLocation.AnyAsync(c => c.Id == id))
        {
            return NotFound();
        }
        if (!await _context.DemandesLocation.AnyAsync(d => d.Id == contratlocation.DemandeLocationId))
        {
            ModelState.AddModelError(nameof(contratlocation.DemandeLocationId), "Sélectionnez une demande existante.");
        }
        if (await _context.ContratsLocation.AnyAsync(c => c.Id != id && c.DemandeLocationId == contratlocation.DemandeLocationId))
        {
            ModelState.AddModelError(nameof(contratlocation.DemandeLocationId), "Cette demande possède déjà un contrat.");
        }
        if (ModelState.IsValid)
        {
            _context.Update(contratlocation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadDemandesAsync();
        return View(contratlocation);
    }

    // GET: CONTRATLOCATIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contratlocation = await _context.ContratsLocation
            .FirstOrDefaultAsync(m => m.Id == id);
        if (contratlocation == null)
        {
            return NotFound();
        }

        return View(contratlocation);
    }

    // POST: CONTRATLOCATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var contratlocation = await _context.ContratsLocation.FindAsync(id);
        if (contratlocation != null)
        {
            _context.ContratsLocation.Remove(contratlocation);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDemandesAsync()
    {
        var demandes = await _context.DemandesLocation.OrderByDescending(d => d.DateDemande).ToListAsync();
        ViewData["DemandeLocationId"] = new SelectList(demandes, "Id", "Id");
    }
}
