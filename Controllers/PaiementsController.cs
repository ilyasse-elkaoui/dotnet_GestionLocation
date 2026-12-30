
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin")]
public class PaiementsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PaiementsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PAIEMENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Paiements.ToListAsync());
    }

    // GET: PAIEMENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paiement = await _context.Paiements
            .FirstOrDefaultAsync(m => m.Id == id);
        if (paiement == null)
        {
            return NotFound();
        }

        return View(paiement);
    }

    // GET: PAIEMENTS/Create
    public async Task<IActionResult> Create()
    {
        await LoadContratsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Montant,DatePaiement,MethodePaiement,MoisConcerne,Statut,ContratLocationId")] Paiement paiement)
    {
        if (!await _context.ContratsLocation.AnyAsync(c => c.Id == paiement.ContratLocationId))
        {
            ModelState.AddModelError(nameof(paiement.ContratLocationId), "Sélectionnez un contrat existant.");
        }
        if (ModelState.IsValid)
        {
            _context.Paiements.Add(paiement);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadContratsAsync();
        return View(paiement);
    }

    // GET: PAIEMENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paiement = await _context.Paiements.FindAsync(id);
        if (paiement == null)
        {
            return NotFound();
        }
        await LoadContratsAsync();
        return View(paiement);
    }

    // POST: PAIEMENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Montant,DatePaiement,MethodePaiement,MoisConcerne,Statut,ContratLocationId")] Paiement paiement)
    {
        if (id != paiement.Id)
        {
            return NotFound();
        }
        if (!await _context.ContratsLocation.AnyAsync(c => c.Id == paiement.ContratLocationId))
        {
            ModelState.AddModelError(nameof(paiement.ContratLocationId), "Sélectionnez un contrat existant.");
        }
        if (ModelState.IsValid)
        {
            _context.Update(paiement);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadContratsAsync();
        return View(paiement);
    }

    // GET: PAIEMENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paiement = await _context.Paiements
            .FirstOrDefaultAsync(m => m.Id == id);
        if (paiement == null)
        {
            return NotFound();
        }

        return View(paiement);
    }

    // POST: PAIEMENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var paiement = await _context.Paiements.FindAsync(id);
        if (paiement != null)
        {
            _context.Paiements.Remove(paiement);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadContratsAsync()
    {
        var contrats = await _context.ContratsLocation.OrderByDescending(c => c.DateDebut).ToListAsync();
        ViewData["ContratLocationId"] = new SelectList(contrats, "Id", "Id");
    }
}
