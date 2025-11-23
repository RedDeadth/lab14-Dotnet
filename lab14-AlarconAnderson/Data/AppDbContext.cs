using Microsoft.EntityFrameworkCore;
using lab14_AlarconAnderson.Models;

namespace lab14_AlarconAnderson.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Nota> Notas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Nota>(entity =>
        {
            entity.ToTable("notas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Contenido).HasColumnName("contenido").IsRequired();
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
            entity.Property(e => e.FechaModificacion).HasColumnName("fecha_modificacion").IsRequired();
        });
    }
}
