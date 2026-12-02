using Blogging.App.Data;
using Microsoft.EntityFrameworkCore;

using var db = new BloggingContext();
Console.WriteLine($"Database: {db.DbPath}");
db.Database.Migrate();

// Create a blog for this run and retain its key for the remaining operations.
Console.WriteLine("Creating a blog");
var newBlog = new Blog { Url = "https://example.com/ef-core" };
db.Blogs.Add(newBlog);
db.SaveChanges();

// Read the blog after saving it to SQLite.
Console.WriteLine("Reading the blog");
var blog = db.Blogs.Single(item => item.BlogId == newBlog.BlogId);
Console.WriteLine($"{blog.BlogId} {blog.Url}");

Console.WriteLine("Updating the blog and adding a post");
blog.Url = "https://example.com/ef-core-updated";
blog.Posts.Add(new Post
{
    Title = "EF Core and SQLite",
    Content = "A blog can have many posts."
});
db.SaveChanges();
Console.WriteLine($"{blog.Url} | {blog.Posts[0].Title}");

Console.WriteLine("Deleting the blog and its post");
db.Remove(blog);
db.SaveChanges();
