using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ezekiel.Timpug.Infrastructure.Models;
using Ezekiel.Timpug.Infrastructure.Data;

namespace Ezekiel.Timpug.Pages.Students
{
    public class Update : PageModel
    {
        private readonly SchoolDbContext _dbContext;

        [BindProperty] public int Id { get; set; }
        [BindProperty] public string CourseCode { get; set; } = "";
        [BindProperty] public string CourseName { get; set; } = "";
        [BindProperty] public int Units { get; set; }
        [BindProperty] public string Department { get; set; } = "";
        [BindProperty] public int YearLevel { get; set; }

        public Update(SchoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task OnGet(int? id = null)
        {
            if (id.HasValue)
            {
                var course = await _dbContext.Courses.FindAsync(id.Value);
                if (course != null)
                {
                    Id = course.Id;
                    CourseCode = course.CourseCode;
                    CourseName = course.CourseName;
                    Units = course.Units;
                    Department = course.Department;
                    YearLevel = course.YearLevel;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
{
    Console.WriteLine($"Model ID: {Id}");

    var course = await _dbContext.Courses.FindAsync(Id);

    if (course == null)
    {
        Console.WriteLine("Course NOT FOUND");
        return Page();
    }

    course.CourseCode = CourseCode;
    course.CourseName = CourseName;
    course.Units = Units;
    course.Department = Department;
    course.YearLevel = YearLevel;

    await _dbContext.SaveChangesAsync();

    Console.WriteLine("UPDATED SUCCESS");

    return RedirectToPage("/Students/Index");
}
    }
}