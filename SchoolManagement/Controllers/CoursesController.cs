using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;

namespace SchoolManagement.Controllers;

public class CoursesController : Controller
{
    private readonly SchoolContext _context;

    // Receive the registered DbContext through dependency injection.
    public CoursesController(SchoolContext context)
    {
        _context = context;
    }

    // GET: /Courses or /Courses/Index
    public async Task<IActionResult> Index()
    {
        // Retrieve all courses and their related departments.
        // AsNoTracking is suitable because we are only displaying data.
        var courses = await _context.Courses
            .Include(c => c.Department)
            .OrderBy(c => c.CourseID)
            .ToListAsync();

        // Pass the retrieved courses to Views/Courses/Index.cshtml.
        return View(courses);
    }
}