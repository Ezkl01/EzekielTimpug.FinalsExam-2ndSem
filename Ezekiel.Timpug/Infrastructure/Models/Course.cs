namespace Ezekiel.Timpug.Infrastructure.Models;

public class Course
{
    public int Id { get; set; }

    public string CourseCode { get; set; } = "";

    public string CourseName { get; set; } = "";

    public int Units { get; set; }

    public string Department { get; set; } = "";

    public int YearLevel { get; set; }
}