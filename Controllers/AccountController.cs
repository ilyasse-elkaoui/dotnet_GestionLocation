using System.Security.Claims;
using GestionLocation.Data;
using GestionLocation.Models;
using GestionLocation.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionLocation.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public AccountController(ApplicationDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.Role is not ("Proprietaire" or "Locataire"))
        {
            ModelState.AddModelError(nameof(model.Role), "Choisissez un type de compte autorisé.");
        }

        var email = model.Email.Trim();
        if (ModelState.IsValid && await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == email.ToLower()))
        {
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var utilisateur = new Utilisateur
        {
            Nom = model.Nom.Trim(),
            Prenom = model.Prenom.Trim(),
            Email = email,
            Telephone = model.Telephone?.Trim(),
            Role = model.Role
        };
        utilisateur.MotDePasseHash = _passwordHasher.HashPassword(utilisateur, model.MotDePasse);
        _context.Utilisateurs.Add(utilisateur);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException sqlException && sqlException.Number is 2601 or 2627)
        {
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
            return View(model);
        }

        await SignInAsync(utilisateur, false);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var utilisateur = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        if (utilisateur is null ||
            _passwordHasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, model.MotDePasse) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Adresse e-mail ou mot de passe incorrect.");
            return View(model);
        }

        await SignInAsync(utilisateur, model.SeSouvenirDeMoi);
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignInAsync(Utilisateur utilisateur, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Name, $"{utilisateur.Prenom} {utilisateur.Nom}"),
            new(ClaimTypes.Email, utilisateur.Email),
            new(ClaimTypes.Role, utilisateur.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = rememberMe });
    }
}
