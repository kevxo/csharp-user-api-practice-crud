using Microsoft.EntityFrameworkCore;
using UsersApiCrud.Models;

namespace UsersApiCrud.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
}