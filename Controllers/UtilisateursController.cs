
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using GestionLocation.Models;
using GestionLocation.Data;

[Authorize(Roles = "Admin")]
public class UtilisateursController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public UtilisateursController(ApplicationDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // GET: UTILISATEURS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Utilisateurs.ToListAsync());
    }

    // GET: UTILISATEURS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var utilisateur = await _context.Utilisateurs
            .FirstOrDefaultAsync(m => m.Id == id);
        if (utilisateur == null)
        {
            return NotFound();
        }

        return View(utilisateur);
    }

    // GET: UTILISATEURS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: UTILISATEURS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Email,Telephone,MotDePasseHash,Role")] Utilisateur utilisateur)
    {
        if (string.IsNullOrWhiteSpace(utilisateur.MotDePasseHash) || utilisateur.MotDePasseHash.Length < 8)
        {
            ModelState.AddModelError(nameof(utilisateur.MotDePasseHash), "Le mot de passe doit contenir au moins 8 caractères.");
        }
        if (utilisateur.Role is not ("Admin" or "Proprietaire" or "Locataire"))
        {
            ModelState.AddModelError(nameof(utilisateur.Role), "Rôle invalide.");
        }
        if (!string.IsNullOrWhiteSpace(utilisateur.Email) &&
            await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == utilisateur.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(utilisateur.Email), "Cette adresse e-mail est déjà utilisée.");
        }

        if (ModelState.IsValid)
        {
            utilisateur.MotDePasseHash = _passwordHasher.HashPassword(utilisateur, utilisateur.MotDePasseHash);
            _context.Utilisateurs.Add(utilisateur);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException sqlException && sqlException.Number is 2601 or 2627)
            {
                ModelState.AddModelError(nameof(utilisateur.Email), "Cette adresse e-mail est déjà utilisée.");
                return View(utilisateur);
            }
            return RedirectToAction(nameof(Index));
        }
        return View(utilisateur);
    }

    // GET: UTILISATEURS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null)
        {
            return NotFound();
        }
        return View(utilisateur);
    }

    // POST: UTILISATEURS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nom,Prenom,Email,Telephone,MotDePasseHash,Role")] Utilisateur utilisateur)
    {
        if (id != utilisateur.Id)
        {
            return NotFound();
        }

        var existing = await _context.Utilisateurs.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        var passwordWasProvided = !string.IsNullOrWhiteSpace(utilisateur.MotDePasseHash);
        if (!passwordWasProvided)
        {
            ModelState.Remove(nameof(utilisateur.MotDePasseHash));
        }
        else if (utilisateur.MotDePasseHash.Length < 8)
        {
            ModelState.AddModelError(nameof(utilisateur.MotDePasseHash), "Le mot de passe doit contenir au moins 8 caractères.");
        }
        if (utilisateur.Role is not ("Admin" or "Proprietaire" or "Locataire"))
        {
            ModelState.AddModelError(nameof(utilisateur.Role), "Rôle invalide.");
        }
        if (!string.IsNullOrWhiteSpace(utilisateur.Email) &&
            await _context.Utilisateurs.AnyAsync(u => u.Id != id && u.Email.ToLower() == utilisateur.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(utilisateur.Email), "Cette adresse e-mail est déjà utilisée.");
        }

        if (ModelState.IsValid)
        {
            existing.Nom = utilisateur.Nom;
            existing.Prenom = utilisateur.Prenom;
            existing.Email = utilisateur.Email;
            existing.Telephone = utilisateur.Telephone;
            existing.Role = utilisateur.Role;
            if (passwordWasProvided)
            {
                existing.MotDePasseHash = _passwordHasher.HashPassword(existing, utilisateur.MotDePasseHash);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(utilisateur);
    }

    // GET: UTILISATEURS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var utilisateur = await _context.Utilisateurs
            .FirstOrDefaultAsync(m => m.Id == id);
        if (utilisateur == null)
        {
            return NotFound();
        }

        return View(utilisateur);
    }

    // POST: UTILISATEURS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur != null)
        {
            _context.Utilisateurs.Remove(utilisateur);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool UtilisateurExists(int? id)
    {
        return _context.Utilisateurs.Any(e => e.Id == id);
    }
}
