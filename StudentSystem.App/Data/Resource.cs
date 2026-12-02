namespace StudentSystem.App.Data;

public class Resource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceType ResourceType { get; set; }
    public string Url { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public Course? Course { get; set; }
}
