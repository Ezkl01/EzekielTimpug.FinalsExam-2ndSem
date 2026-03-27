using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ezekiel.Timpug.Infrastructure.Models;
using Ezekiel.Timpug.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ezekiel.Timpug.Pages.Students;

public class Create : PageModel
{
    private readonly SchoolDbContext _dbContext;  

    // ✅ Bind all Course fields
    [BindProperty]
    public string CourseCode { get; set; } = "";

    [BindProperty]
    public string CourseName { get; set; } = "";

    [BindProperty]
    public int Units { get; set; }

    [BindProperty]
    public string Department { get; set; } = "";

    [BindProperty]
    public int YearLevel { get; set; }

    public Create(SchoolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void OnPost()
    {

        var course = new Course
        {
            CourseCode = CourseCode,
            CourseName = CourseName,
            Units = Units,
            Department = Department,
            YearLevel = YearLevel
        };

        _dbContext.Courses.Add(course);
        _dbContext.SaveChanges();

        Response.Redirect("/Students");
    }
}
