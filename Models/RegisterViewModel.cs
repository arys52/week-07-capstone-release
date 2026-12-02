using System.ComponentModel.DataAnnotations;

namespace StudentDirectory.Models;

public sealed class RegisterViewModel : IValidatableObject
{
    [Display(Name = "Аты"), Required(ErrorMessage = "Атыңызды енгізіңіз."), StringLength(80)]
    public string FirstName { get; set; } = "";

    [Display(Name = "Тегі"), Required(ErrorMessage = "Тегіңізді енгізіңіз."), StringLength(80)]
    public string LastName { get; set; } = "";

    [Display(Name = "Электрондық пошта"), Required(ErrorMessage = "Пошта мекенжайын енгізіңіз."), EmailAddress(ErrorMessage = "Пошта пішімі жарамсыз."), StringLength(254)]
    public string Email { get; set; } = "";

    [Display(Name = "Құпиясөз"), Required(ErrorMessage = "Құпиясөзді енгізіңіз."), StringLength(128, MinimumLength = 12, ErrorMessage = "Құпиясөз 12–128 таңба болуы керек."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Құпиясөзді растаңыз"), Required(ErrorMessage = "Құпиясөзді қайта енгізіңіз."), Compare(nameof(Password), ErrorMessage = "Құпиясөздер сәйкес емес."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FirstName?.Any(char.IsControl) == true)
            yield return new ValidationResult("Атыңызды бір жолға енгізіңіз.", new[] { nameof(FirstName) });

        if (LastName?.Any(char.IsControl) == true)
            yield return new ValidationResult("Тегіңізді бір жолға енгізіңіз.", new[] { nameof(LastName) });
    }
}
