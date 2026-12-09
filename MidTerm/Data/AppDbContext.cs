using Microsoft.EntityFrameworkCore;

namespace MidTerm.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

}