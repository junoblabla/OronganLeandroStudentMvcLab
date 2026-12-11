using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Student
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    [Required]
    public string Course { get; set; } = string.Empty;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
