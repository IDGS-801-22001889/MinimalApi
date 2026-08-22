using Microsoft.EntityFrameworkCore;
using EmpleadosApi.Models;

namespace EmpleadosApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<EmpleadoDepartamento> EmpleadoDepartamentos => Set<EmpleadoDepartamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<EmpleadoDepartamento>()
            .HasKey(ed => new { ed.EmpleadoId, ed.DepartamentoId });

        
        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.Ciudad)
            .WithMany(c => c.Empleados)
            .HasForeignKey(e => e.CiudadId);

        
        modelBuilder.Entity<EmpleadoDepartamento>()
            .HasOne(ed => ed.Empleado)
            .WithMany(e => e.EmpleadoDepartamentos)
            .HasForeignKey(ed => ed.EmpleadoId);

        
        modelBuilder.Entity<EmpleadoDepartamento>()
            .HasOne(ed => ed.Departamento)
            .WithMany(d => d.EmpleadoDepartamentos)
            .HasForeignKey(ed => ed.DepartamentoId);

        modelBuilder.Entity<Empleado>()
            .Property(e => e.Sueldo).HasColumnType("decimal(10,2)");

        
        modelBuilder.Entity<Ciudad>().HasData(
            new Ciudad { CiudadId = 1, Nombre = "León" },
            new Ciudad { CiudadId = 2, Nombre = "Guanajuato" },
            new Ciudad { CiudadId = 3, Nombre = "Irapuato" },
            new Ciudad { CiudadId = 4, Nombre = "Celaya" }
        );

        base.OnModelCreating(modelBuilder);
    }
}