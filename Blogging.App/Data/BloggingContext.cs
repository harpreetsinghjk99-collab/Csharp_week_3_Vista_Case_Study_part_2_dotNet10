using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Blogging.App.Data;

public class BloggingContext : DbContext
{
    public DbSet<Blog> Blogs { get; set; } = null!;
    public DbSet<Post> Posts { get; set; } = null!;

    public string DbPath { get; }

    public BloggingContext()
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var folder = string.IsNullOrEmpty(documents)
            ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create)
            : documents;
        DbPath = Path.Combine(folder, "blogging.net10.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connection = new SqliteConnectionStringBuilder { DataSource = DbPath, ForeignKeys = true };
        optionsBuilder.UseSqlite(connection.ToString());
    }
}
