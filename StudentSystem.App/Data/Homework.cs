namespace StudentSystem.App.Data;

public class Homework
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateOnly SubmissionDate { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
}
