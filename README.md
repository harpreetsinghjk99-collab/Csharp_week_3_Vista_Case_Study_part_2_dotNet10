# Vista Case Study — Week 3 EF Core Lab

This .NET 10 solution contains the four console applications from the Week 3 lab. Each project uses Entity Framework Core 10.0.15, has its own initial migration, and prints the path to its SQLite database. Databases are saved in Documents, with the local application data directory as a fallback.

| Task | Project | What to inspect |
| --- | --- | --- |
| 1. Vista Trainers | `Vista.App` | Categories, trainers, the trainer-category join table, and sessions |
| 2. Blog Along | `Blogging.App` | A one-to-many relationship and create, read, update, and delete operations |
| 3. Timesheets | `Timesheets.App` | Timesheets linked to staff, clients, and locations |
| 4. Student System | `StudentSystem.App` | Student enrolments, homework, course resources, and course-cost reports |

## Run the exercises

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and run these commands from the solution directory.

```sh
dotnet tool restore
dotnet build Vista.slnx

dotnet ef database update --project Vista.App
dotnet run --project Vista.App

dotnet run --project Blogging.App

dotnet ef database update --project Timesheets.App
dotnet run --project Timesheets.App

dotnet ef database update --project StudentSystem.App
dotnet run --project StudentSystem.App
```

In Visual Studio 2026, open `Vista.slnx`. For the exercise you want to run, set its project as the startup project and select it as the default project in Package Manager Console. Run `Update-Database` before starting Vista Trainers, Timesheets, or Student System. Blog Along applies its initial migration when it runs.

## Follow the lab

- **Vista Trainers** uses the Part 1 model, migration, and sample data. The console lists categories and trainers.
- **Blog Along** follows the [Microsoft EF Core Getting Started guide](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app). Set breakpoints after each `SaveChanges()` call and refresh the Blogs and Posts tables in DB Browser for SQLite. The final step deletes the blog created during that run and its post.
- **Timesheets** uses required links from each timesheet to a staff member, client, and location. Client contact fields are optional. The console shows the linked records and minutes worked.
- **Student System** uses a composite key for student-course enrolments and materialises prices before aggregating decimals in C#. The four reports show student homework, course resources, courses with more than five resources, and student course costs. Seed data includes a student with no enrolments and a course with six resources.

To update a database after changing its model or seed data, scaffold a new migration for that project and apply it. For example:

```sh
dotnet ef migrations add DescribeYourChange --project StudentSystem.App --output-dir Data/Migrations
dotnet ef database update --project StudentSystem.App
```
