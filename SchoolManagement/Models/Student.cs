using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagement.Models;

public class Student
{
    // Primary key: uniquely identifies each student.
    [Key]
    public int ID { get; set; }

    // Required name with a maximum length of 50 characters.
    // Must begin with an uppercase letter and contain only letters.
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

    // Display the date without its time component.
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    [Display(Name = "Enrollment Date")]
    public DateOnly EnrollmentDate { get; set; }

    // Calculated property: generated from existing properties,
    // rather than stored as a separate database column.
    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstMidName} {LastName}";

    // Navigation property: one student can have many enrollments.
    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}