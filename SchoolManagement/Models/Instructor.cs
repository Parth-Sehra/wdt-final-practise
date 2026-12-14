using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagement.Models;

public class Instructor
{
    [Key]
    public int ID { get; set; }

    // Apply the same name validation rules as Student.
    [Required]
    [StringLength(50)]
    [RegularExpression(@"^[A-Z][A-Za-z]*$",
        ErrorMessage = "First name must start with an uppercase letter and contain only letters.")]
    [Display(Name = "First Name")]
    public string FirstMidName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [RegularExpression(@"^[A-Z][A-Za-z]*$",
        ErrorMessage = "Last name must start with an uppercase letter and contain only letters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    // Calculate the full name without storing another column.
    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstMidName} {LastName}";

    // One instructor can teach multiple courses through CourseAssignment.
    public ICollection<CourseAssignment> CourseAssignments { get; set; }
        = new List<CourseAssignment>();

    // An instructor may have one office assignment or none.
    public OfficeAssignment? OfficeAssignment { get; set; }
}