
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin")]
public class TypeBiensController : Controller
{
    private readonly ApplicationDbContext _context;

    public TypeBiensController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TYPEBIENS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.TypesBiens.ToListAsync());
    }

    // GET: TYPEBIENS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var typebien = await _context.TypesBiens
            .FirstOrDefaultAsync(m => m.Id == id);
        if (typebien == null)
        {
            return NotFound();
        }

        return View(typebien);
    }

    // GET: TYPEBIENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TYPEBIENS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Libelle,BiensImmobiliers")] TypeBien typebien)
    {
        if (ModelState.IsValid)
        {
            _context.Add(typebien);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(typebien);
    }

    // GET: TYPEBIENS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var typebien = await _context.TypesBiens.FindAsync(id);
        if (typebien == null)
        {
            return NotFound();
        }
        return View(typebien);
    }

    // POST: TYPEBIENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Libelle,BiensImmobiliers")] TypeBien typebien)
    {
        if (id != typebien.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(typebien);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TypeBienExists(typebien.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(typebien);
    }

    // GET: TYPEBIENS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var typebien = await _context.TypesBiens
            .FirstOrDefaultAsync(m => m.Id == id);
        if (typebien == null)
        {
            return NotFound();
        }

        return View(typebien);
    }

    // POST: TYPEBIENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var typebien = await _context.TypesBiens.FindAsync(id);
        if (typebien != null)
        {
            _context.TypesBiens.Remove(typebien);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TypeBienExists(int? id)
    {
        return _context.TypesBiens.Any(e => e.Id == id);
    }
}
