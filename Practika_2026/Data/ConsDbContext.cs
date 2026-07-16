using Microsoft.EntityFrameworkCore;
using Practika_2026.Models;

namespace Practika_2026.Data;

public class ConsDbContext : DbContext
{
    public DbSet<Person> People { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=birthdays.db");
    }
}
