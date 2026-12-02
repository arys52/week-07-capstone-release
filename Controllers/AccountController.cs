using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentDirectory.Data;
using StudentDirectory.Models;

namespace StudentDirectory.Controllers;

public sealed class AccountController(AppDbContext db, UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var email = form.Email.Trim();
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (await users.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(form.Email), "Бұл пошта мекенжайы тіркелген.");
            return View(form);
        }

        var user = new ApplicationUser
        {
            UserName = email, Email = email, FirstName = form.FirstName.Trim(), LastName = form.LastName.Trim()
        };
        var created = await users.CreateAsync(user, form.Password);
        if (!created.Succeeded)
        {
            ModelState.AddModelError("", "Тіркелу мүмкін болмады. Басқа пошта қолданып, кемінде 12 таңбалы құпиясөз енгізіңіз. Құпиясөзде бас және кіші әріп, сан және арнайы таңба болсын.");
            return View(form);
        }

        var assigned = await users.AddToRoleAsync(user, "Student");
        if (!assigned.Succeeded)
            throw new InvalidOperationException("Student role could not be assigned.");

        await transaction.CommitAsync();
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Students");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(AccountForm form, string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
            return View(form);

        var result = await signIn.PasswordSignInAsync(form.Email.Trim(), form.Password, isPersistent: false, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Пошта немесе құпиясөз қате. Бірнеше рет қате енгізсеңіз, кейінірек қайталап көріңіз.");
            return View(form);
        }

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Students");
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        return View();
    }
}
