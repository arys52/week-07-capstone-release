using System.ComponentModel.DataAnnotations;

namespace StudentDirectory.Models;

public sealed class AccountForm
{
    [Display(Name = "Электрондық пошта"), Required(ErrorMessage = "Пошта мекенжайын енгізіңіз."), EmailAddress(ErrorMessage = "Пошта пішімі жарамсыз."), StringLength(254)]
    public string Email { get; set; } = "";

    [Display(Name = "Құпиясөз"), Required(ErrorMessage = "Құпиясөзді енгізіңіз."), DataType(DataType.Password), StringLength(128)]
    public string Password { get; set; } = "";
}
