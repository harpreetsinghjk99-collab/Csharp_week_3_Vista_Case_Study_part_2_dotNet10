namespace StudentSystem.App.Data;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }

    public List<StudentCourse> StudentCourses { get; set; } = new();
    public List<Resource> Resources { get; set; } = new();
    public List<Homework> HomeworkSubmissions { get; set; } = new();
}
