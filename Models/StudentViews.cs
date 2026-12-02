using System.ComponentModel.DataAnnotations;

namespace StudentDirectory.Models;

public sealed class StudentForm
{
    public int Id { get; set; }
    public Guid Version { get; set; }
    [Display(Name = "Аты"), Required(ErrorMessage = "Атын енгізіңіз."), StringLength(80)]
    public string FirstName { get; set; } = "";
    [Display(Name = "Тегі"), Required(ErrorMessage = "Тегін енгізіңіз."), StringLength(80)]
    public string LastName { get; set; } = "";
    [Display(Name = "Мамандығы"), Required(ErrorMessage = "Мамандығын енгізіңіз."), StringLength(120)]
    public string Specialty { get; set; } = "";
    [Display(Name = "Аватар")] public IFormFile? Avatar { get; set; }
}

public sealed record StudentIndex(IReadOnlyList<Student> Students, string SearchString, int PageNumber, int TotalPages, int TotalCount);
