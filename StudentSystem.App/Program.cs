using Microsoft.EntityFrameworkCore;
using StudentSystem.App.Data;

using var db = new StudentSystemDbContext();
Console.WriteLine($"Database: {db.DbPath}");

if (!File.Exists(db.DbPath))
{
    Console.Error.WriteLine("Create the database first with dotnet ef database update --project StudentSystem.App.");
    return 1;
}

ListStudentsAndHomework(db);
ListCoursesAndResources(db);
ListCoursesWithMoreThanFiveResources(db);
ListStudentCourseCosts(db);
return 0;

static void ListStudentsAndHomework(StudentSystemDbContext db)
{
    var students = db.Students.AsNoTracking()
        .Include(student => student.HomeworkSubmissions)
        .OrderBy(student => student.Name)
        .ToList();

    Console.WriteLine("\nStudents and homework");
    foreach (var student in students)
    {
        Console.WriteLine(student.Name);
        foreach (var homework in student.HomeworkSubmissions.OrderBy(item => item.SubmissionDate))
        {
            Console.WriteLine($"  {homework.Content} | {homework.ContentType}");
        }
    }
}

static void ListCoursesAndResources(StudentSystemDbContext db)
{
    var courses = db.Courses.AsNoTracking()
        .Include(course => course.Resources)
        .OrderBy(course => course.StartDate)
        .ThenByDescending(course => course.EndDate)
        .ToList();

    Console.WriteLine("\nCourses and resources");
    foreach (var course in courses)
    {
        Console.WriteLine($"{course.Name} | {course.Description}");
        foreach (var resource in course.Resources.OrderBy(item => item.Id))
        {
            Console.WriteLine($"  {resource.Id} | {resource.Name} | {resource.ResourceType} | " +
                $"{resource.Url} | Course ID {resource.CourseId}");
        }
    }
}

static void ListCoursesWithMoreThanFiveResources(StudentSystemDbContext db)
{
    var courses = db.Courses
        .Select(course => new { course.Name, course.StartDate, ResourceCount = course.Resources.Count })
        .Where(course => course.ResourceCount > 5)
        .OrderByDescending(course => course.ResourceCount)
        .ThenByDescending(course => course.StartDate)
        .ToList();

    Console.WriteLine("\nCourses with more than five resources");
    foreach (var course in courses)
    {
        Console.WriteLine($"{course.Name} | {course.ResourceCount}");
    }
}

static void ListStudentCourseCosts(StudentSystemDbContext db)
{
    // Load prices before ordering and aggregating decimal values in C#.
    var students = db.Students
        .Select(student => new
        {
            student.Name,
            Prices = student.StudentCourses.Select(enrolment => enrolment.Course!.Price).ToList()
        })
        .ToList();

    var costs = students.Select(student => new
    {
        student.Name,
        CourseCount = student.Prices.Count,
        TotalPrice = student.Prices.Sum(),
        AveragePrice = student.Prices.Count == 0 ? 0m : student.Prices.Average()
    })
        .OrderByDescending(student => student.TotalPrice)
        .ThenByDescending(student => student.CourseCount)
        .ThenBy(student => student.Name, StringComparer.Ordinal);

    Console.WriteLine("\nStudent course costs");
    Console.WriteLine("Student | Courses | Total price | Average price");
    foreach (var student in costs)
    {
        Console.WriteLine($"{student.Name} | {student.CourseCount} | " +
            $"{student.TotalPrice:F2} | {student.AveragePrice:F2}");
    }
}
