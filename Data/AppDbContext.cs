using Herencia.Models;
using Microsoft.EntityFrameworkCore;

namespace Herencia.Data;

// Nombrar DbContext y heredar
public class AppDbContext : DbContext
{
    // TPH (Table-Per-Hierarchy): Solo mapeamos la clase base 'Persona'
    // EF Core incluirá automáticamente a Estudiante e Instructor
    public DbSet<Persona> Personas { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
}