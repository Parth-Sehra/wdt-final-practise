using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;

namespace SchoolManagement.Models;

public class Department
{
    [Key]
    public int DepartmentID { get; set; }

    // Department name must contain between 3 and 50 characters.
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    // Decimal is suitable for monetary values.
    // Store up to 18 digits, including 2 decimal places.
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Budget { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    [Display(Name = "Start Date")]
    public DateOnly StartDate { get; set; }

    // Optional foreign key: a department may not have an administrator.
    public int? InstructorID { get; set; }

    // Connect Administrator to the InstructorID foreign key.
    [ForeignKey(nameof(InstructorID))]
    public Instructor? Administrator { get; set; }

    // One department can offer multiple courses.
    public ICollection<Course> Courses { get; set; }
        = new List<Course>();
}