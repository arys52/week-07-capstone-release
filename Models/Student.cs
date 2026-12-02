using System.ComponentModel.DataAnnotations;

namespace StudentDirectory.Models;

public sealed class Student
{
    public int Id { get; set; }
    [MaxLength(80)] public string FirstName { get; set; } = "";
    [MaxLength(80)] public string LastName { get; set; } = "";
    [MaxLength(120)] public string Specialty { get; set; } = "";
    [ConcurrencyCheck] public Guid Version { get; set; } = Guid.NewGuid();
    [MaxLength(80)] public string? ProfileImagePath { get; set; }
}
