using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace StudentSystem.App.Data;

public class StudentSystemDbContext : DbContext
{
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Resource> Resources { get; set; } = null!;
    public DbSet<Homework> Homework { get; set; } = null!;
    public DbSet<StudentCourse> StudentCourses { get; set; } = null!;

    public string DbPath { get; }

    public StudentSystemDbContext()
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var folder = string.IsNullOrEmpty(documents)
            ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create)
            : documents;
        DbPath = Path.Combine(folder, "student-system.net10.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connection = new SqliteConnectionStringBuilder { DataSource = DbPath, ForeignKeys = true };
        optionsBuilder.UseSqlite(connection.ToString());
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<StudentCourse>()
            .HasKey(enrolment => new { enrolment.StudentId, enrolment.CourseId });

        builder.Entity<Resource>()
            .Property(resource => resource.ResourceType)
            .HasConversion<string>();

        builder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Aisha Khan", RegisteredOn = new DateOnly(2026, 9, 1) },
            new Student { Id = 2, Name = "Ben Taylor", RegisteredOn = new DateOnly(2026, 9, 2) },
            new Student { Id = 3, Name = "Casey Morgan", RegisteredOn = new DateOnly(2026, 9, 3) },
            new Student { Id = 4, Name = "Drew Patel", RegisteredOn = new DateOnly(2026, 9, 4) });

        builder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "Entity Framework Core", Description = "Model and query relational data.",
                StartDate = new DateOnly(2026, 9, 14), EndDate = new DateOnly(2026, 10, 26), Price = 120.50m },
            new Course { Id = 2, Name = "C# Fundamentals", Description = "Write and debug C# console apps.",
                StartDate = new DateOnly(2026, 9, 14), EndDate = new DateOnly(2026, 10, 12), Price = 79.50m },
            new Course { Id = 3, Name = "Web APIs",
                StartDate = new DateOnly(2026, 10, 5), EndDate = new DateOnly(2026, 11, 9), Price = 200.00m });

        builder.Entity<StudentCourse>().HasData(
            new StudentCourse { StudentId = 1, CourseId = 1 },
            new StudentCourse { StudentId = 1, CourseId = 2 },
            new StudentCourse { StudentId = 2, CourseId = 1 },
            new StudentCourse { StudentId = 4, CourseId = 3 });

        builder.Entity<Resource>().HasData(
            new Resource { Id = 1, CourseId = 1, Name = "SQLite setup", ResourceType = ResourceType.Video,
                Url = "https://example.com/ef/01" },
            new Resource { Id = 2, CourseId = 1, Name = "Entities and keys", ResourceType = ResourceType.Presentation,
                Url = "https://example.com/ef/02" },
            new Resource { Id = 3, CourseId = 1, Name = "Relationships", ResourceType = ResourceType.Document,
                Url = "https://example.com/ef/03" },
            new Resource { Id = 4, CourseId = 1, Name = "Initial migration", ResourceType = ResourceType.Video,
                Url = "https://example.com/ef/04" },
            new Resource { Id = 5, CourseId = 1, Name = "Query worksheet", ResourceType = ResourceType.Document,
                Url = "https://example.com/ef/05" },
            new Resource { Id = 6, CourseId = 1, Name = "Starter project", ResourceType = ResourceType.Other,
                Url = "https://example.com/ef/06" },
            new Resource { Id = 7, CourseId = 2, Name = "Console apps", ResourceType = ResourceType.Video,
                Url = "https://example.com/csharp/01" });

        builder.Entity<Homework>().HasData(
            new Homework { Id = 1, StudentId = 1, CourseId = 1, Content = "relationships.pdf",
                ContentType = "application/pdf", SubmissionDate = new DateOnly(2026, 9, 25) },
            new Homework { Id = 2, StudentId = 1, CourseId = 2, Content = "console-app.zip",
                ContentType = "application/zip", SubmissionDate = new DateOnly(2026, 9, 27) },
            new Homework { Id = 3, StudentId = 2, CourseId = 1, Content = "migrations.pdf",
                ContentType = "application/pdf", SubmissionDate = new DateOnly(2026, 10, 2) });
    }
}
