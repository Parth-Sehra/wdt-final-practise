using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Models;

// Enum restricts grades to a predefined set of values.
public enum Grade
{
    A,
    B,
    C,
    D,
    E,
    F
}

public class Enrollment
{
    [Key]
    public int EnrollmentID { get; set; }

    // Foreign keys identifying the student and enrolled course.
    public int CourseID { get; set; }

    public int StudentID { get; set; }

    // Nullable because a student may not have received a grade yet.
    public Grade? Grade { get; set; }

    // Navigation properties for retrieving related entity data.
    public Course Course { get; set; } = null!;

    public Student Student { get; set; } = null!;
}