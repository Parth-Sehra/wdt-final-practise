using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;

namespace SchoolManagement.Controllers;

public class InstructorsController : Controller
{
    private readonly SchoolContext _context;

    // Receive the registered database context through DI.
    public InstructorsController(SchoolContext context)
    {
        _context = context;
    }

    // GET: /Instructors or /Instructors/Index
    public async Task<IActionResult> Index()
    {
        // Load all instructors and their optional office assignments.
        var instructors = await _context.Instructors
            .Include(i => i.OfficeAssignment)
            .OrderBy(i => i.ID)
            .ToListAsync();

        // Pass the instructor collection to the Index view.
        return View(instructors);
    }
}