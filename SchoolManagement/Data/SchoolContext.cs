using Microsoft.EntityFrameworkCore;
using SchoolManagement.Models;

namespace SchoolManagement.Data;

public class SchoolContext : DbContext
{
    // Retrieve database configuration through dependency injection
    // and pass it to EF Core's DbContext class.
    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    // DbSets provide access to each entity in the database.
    public DbSet<Student> Students { get; set; }
    public DbSet<Instructor> Instructors {get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<OfficeAssignment> OfficeAssignments { get; set; }
    public DbSet<CourseAssignment> CourseAssignments { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    // Configure database mappings and relationships.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Explicitly map each entity to its corresponding table.
        modelBuilder.Entity<Student>().ToTable("Student");
        modelBuilder.Entity<Instructor>().ToTable("Instructor");
        modelBuilder.Entity<Department>().ToTable("Department");
        modelBuilder.Entity<Course>().ToTable("Course");
        modelBuilder.Entity<OfficeAssignment>().ToTable("OfficeAssignment");
        modelBuilder.Entity<CourseAssignment>().ToTable("CourseAssignment");
        modelBuilder.Entity<Enrollment>().ToTable("Enrollment");

        // An instructor may administer multiple departments.
        // A department can have an administrator or none.
        modelBuilder.Entity<Department>()
            .HasOne(d => d.Administrator)
            .WithMany()
            .HasForeignKey(d => d.InstructorID)
            .IsRequired(false);

        // An instructor can have at most one office assignment.
        // InstructorID is both the primary key and foreign key.
        modelBuilder.Entity<OfficeAssignment>()
            .HasOne(o => o.Instructor)
            .WithOne(i => i.OfficeAssignment)
            .HasForeignKey<OfficeAssignment>(o => o.InstructorID);
    }
}