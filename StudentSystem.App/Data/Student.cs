namespace StudentSystem.App.Data;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateOnly RegisteredOn { get; set; }
    public DateOnly? BirthDay { get; set; }

    public List<StudentCourse> StudentCourses { get; set; } = new();
    public List<Homework> HomeworkSubmissions { get; set; } = new();
}
