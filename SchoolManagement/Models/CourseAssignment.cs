using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

// Composite primary key: both IDs together identify an assignment.
[PrimaryKey(nameof(CourseID), nameof(InstructorID))]
public class CourseAssignment
{
    // Foreign key referencing Course.
    public int CourseID { get; set; }

    // Foreign key referencing Instructor.
    public int InstructorID { get; set; }

    // Navigation properties for the two related entities.
    public Course Course { get; set; } = null!;

    public Instructor Instructor { get; set; } = null!;
}