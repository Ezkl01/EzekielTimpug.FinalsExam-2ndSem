using Microsoft.EntityFrameworkCore;
using Ezekiel.Timpug.Infrastructure.Models;

namespace Ezekiel.Timpug.Infrastructure.Data;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {    
    }

    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(e => e.CourseCode)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.CourseName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Units)
                  .IsRequired();

            entity.Property(e => e.Department)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.YearLevel)
                  .IsRequired();
        });
    }
}