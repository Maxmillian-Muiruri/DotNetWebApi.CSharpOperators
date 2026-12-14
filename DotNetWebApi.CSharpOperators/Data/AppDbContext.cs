using DotNetWebApi.CSharpOperators.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNetWebApi.CSharpOperators.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
}
