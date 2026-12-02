using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDirectory.Data;
using StudentDirectory.Models;
using StudentDirectory.Services;

namespace StudentDirectory.Controllers;

[Authorize]
public sealed class StudentsController(AppDbContext db, AvatarStorage avatars, ILogger<StudentsController> logger) : Controller
{
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        const int pageSize = 5;
        var search = searchString?.Trim() ?? "";
        var query = db.Students.AsNoTracking();
        if (search.Length > 0)
            query = query.Where(student => student.FirstName.Contains(search) ||
                                           student.LastName.Contains(search) ||
                                           student.Specialty.Contains(search));

        var total = await query.CountAsync();
        var totalPages = total == 0 ? 1 : (total - 1) / pageSize + 1;
        var current = Math.Clamp(pageNumber, 1, totalPages);
        var students = await query.OrderBy(student => student.Id)
            .Skip((current - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(new StudentIndex(students, search, current, totalPages, total));
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await db.Students.AsNoTracking().SingleOrDefaultAsync(student => student.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Avatar(int id)
    {
        var relativePath = await db.Students.Where(student => student.Id == id)
            .Select(student => student.ProfileImagePath)
            .SingleOrDefaultAsync();
        var path = avatars.GetFile(relativePath);
        if (path is null || !System.IO.File.Exists(path))
            return NotFound();

        return PhysicalFile(path, "image/png");
    }

    [Authorize(Roles = "Admin"), HttpGet]
    public IActionResult Create() => View("Form", new StudentForm());

    [Authorize(Roles = "Admin"), HttpPost]
    public Task<IActionResult> Create(StudentForm form, CancellationToken cancellationToken)
    {
        form.Id = 0;
        return SaveAsync(form, new Student(), isNew: true, cancellationToken);
    }

    [Authorize(Roles = "Admin"), HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : View("Form", new StudentForm
        {
            Id = student.Id, FirstName = student.FirstName, LastName = student.LastName,
            Specialty = student.Specialty, Version = student.Version
        });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> Edit(int id, StudentForm form, CancellationToken cancellationToken)
    {
        if (id != form.Id)
            return BadRequest();

        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : await SaveAsync(form, student, isNew: false, cancellationToken);
    }

    private async Task<IActionResult> SaveAsync(StudentForm form, Student student, bool isNew, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View("Form", form);

        var (path, error) = await avatars.SaveAsync(form.Avatar, cancellationToken);
        if (error is not null)
        {
            logger.LogInformation("Avatar rejected: {Reason}", error);
            ModelState.AddModelError(nameof(form.Avatar), error);
            return View("Form", form);
        }

        var previousAvatar = student.ProfileImagePath;
        student.FirstName = form.FirstName.Trim();
        student.LastName = form.LastName.Trim();
        student.Specialty = form.Specialty.Trim();
        student.ProfileImagePath = path ?? previousAvatar;
        if (isNew)
            db.Students.Add(student);
        else
        {
            db.Entry(student).Property(row => row.Version).OriginalValue = form.Version;
            student.Version = Guid.NewGuid();
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            avatars.Delete(path);
            logger.LogWarning("Student {Id} edit was rejected because its version changed.", student.Id);
            return Conflict("Жазба өзгертілген. Профильді қайта ашып, өзгерістерді енгізіңіз.");
        }
        catch
        {
            avatars.Delete(path);
            throw;
        }

        if (path is not null)
            avatars.Delete(previousAvatar);

        TempData["Message"] = isNew ? "Студент қосылды." : "Өзгерістер сақталды.";
        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    [Authorize(Roles = "Admin"), HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = "Admin"), HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, Guid version)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null)
            return NotFound();

        db.Entry(student).Property(row => row.Version).OriginalValue = version;
        db.Students.Remove(student);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            logger.LogWarning("Student {Id} deletion was rejected because its version changed.", id);
            return Conflict("Жазба өзгертілген. Профильді қайта ашып, жоюды растаңыз.");
        }

        avatars.Delete(student.ProfileImagePath);
        TempData["Message"] = "Студент жазбасы жойылды.";
        return RedirectToAction(nameof(Index));
    }
}
