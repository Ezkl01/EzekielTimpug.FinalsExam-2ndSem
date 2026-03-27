using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ezekiel.Timpug.Infrastructure.Models;
using Ezekiel.Timpug.Infrastructure.Data;

namespace Ezekiel.Timpug.Pages.Students
{
    public class Index : PageModel
{
    private SchoolDbContext _dbContext;

    public List<Course> Courses { get; set; } = new List<Course>();

    public string? Keyword { get; set; }
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
    public int? TotalPages { get; set; }
    public int? TotalRecords { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }

    public Index(SchoolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task OnGet(int? pageIndex = 1, int? pageSize = 10, string? sortBy = "coursename", string? sortOrder = "asc", string? keyword = "")
    {
        keyword = keyword?.ToLower() ?? "";

        IQueryable<Course> query = _dbContext.Courses;

        // 🔍 FILTERING (3 fields required)
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(a =>
                a.CourseCode.ToLower().Contains(keyword) ||
                a.CourseName.ToLower().Contains(keyword) ||
                a.Department.ToLower().Contains(keyword)
            );
            Keyword = keyword;
        }

        // 🔽 SORTING
        sortBy = sortBy?.ToLower() ?? "coursename";
        sortOrder = sortOrder?.ToLower() ?? "asc";

        if (sortBy == "coursecode" && sortOrder == "asc")
        {
            query = query.OrderBy(s => s.CourseCode);
        }
        else if (sortBy == "coursecode" && sortOrder == "desc")
        {
            query = query.OrderByDescending(s => s.CourseCode);
        }
        else if (sortBy == "coursename" && sortOrder == "asc")
        {
            query = query.OrderBy(s => s.CourseName);
        }
        else if (sortBy == "coursename" && sortOrder == "desc")
        {
            query = query.OrderByDescending(s => s.CourseName);
        }
        else if (sortBy == "units" && sortOrder == "asc")
        {
            query = query.OrderBy(s => s.Units);
        }
        else if (sortBy == "units" && sortOrder == "desc")
        {
            query = query.OrderByDescending(s => s.Units);
        }
        else if (sortBy == "department" && sortOrder == "asc")
        {
            query = query.OrderBy(s => s.Department);
        }
        else if (sortBy == "department" && sortOrder == "desc")
        {
            query = query.OrderByDescending(s => s.Department);
        }
        else if (sortBy == "yearlevel" && sortOrder == "asc")
        {
            query = query.OrderBy(s => s.YearLevel);
        }
        else if (sortBy == "yearlevel" && sortOrder == "desc")
        {
            query = query.OrderByDescending(s => s.YearLevel);
        }

        // 📄 PAGING
        var skip = ((pageIndex ?? 1) - 1) * (pageSize ?? 10);
        var take = pageSize ?? 10;

        // total records BEFORE paging
        TotalRecords = await _dbContext.Courses.CountAsync();

        query = query.Skip(skip).Take(take);

        Courses = await query.ToListAsync();

        // 📊 PAGE INFO
        Keyword = keyword;
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(TotalRecords.Value / (double)(pageSize ?? 10));
        SortBy = sortBy;
        SortOrder = sortOrder;
    }
}

}