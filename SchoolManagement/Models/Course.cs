using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Models;

public class Course
{
    [Key]
    public int CourseID { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    // Only allow credit values between 0 and 5, inclusive.
    [Range(0, 5, ErrorMessage = "Credits must be between 0 and 5.")]
    public int Credits { get; set; }

    // Required foreign key: every course belongs to a department.
    public int DepartmentID { get; set; }

    // Navigation property for accessing the related Department.
    public Department Department { get; set; } = null!;

    // One course can have multiple student enrollments.
    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();

    // One course can be assigned to multiple instructors.
    public ICollection<CourseAssignment> CourseAssignments { get; set; }
        = new List<CourseAssignment>();
}