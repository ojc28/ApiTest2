using ApiTest2.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTest2.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Empleado> Empleados=>Set<Empleado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       modelBuilder.Entity<Empleado>().Property(e => e.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
