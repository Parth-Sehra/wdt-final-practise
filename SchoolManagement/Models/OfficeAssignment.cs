using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagement.Models;

public class OfficeAssignment
{
    // Shared primary and foreign key.
    // Each instructor can have at most one office assignment.
    [Key]
    [ForeignKey(nameof(Instructor))]
    public int InstructorID { get; set; }

    [StringLength(50)]
    public string? Location { get; set; }

    // Every office assignment belongs to an existing instructor.
    public Instructor Instructor { get; set; } = null!;
}