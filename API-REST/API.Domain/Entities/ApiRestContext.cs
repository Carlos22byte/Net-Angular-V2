using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Entities;

public partial class ApiRestContext : DbContext
{
    public ApiRestContext()
    {
    }

    public ApiRestContext(DbContextOptions<ApiRestContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<PeliculaSalaCine> PeliculaSalaCines { get; set; }

    public virtual DbSet<SalaCine> SalaCines { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=API_REST;Trusted_Connection=True;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.IdPelicula).HasName("PK__Pelicula__60537FD0B79FC418");

            entity.ToTable("Pelicula");

            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        modelBuilder.Entity<PeliculaSalaCine>(entity =>
        {
            entity.HasKey(e => e.IdPeliculaSala).HasName("PK__Pelicula__AB0BD96224659003");

            entity.ToTable("PeliculaSalaCine");

            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaPublicacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.PeliculaSalaCines)
                .HasForeignKey(d => d.IdPelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PeliculaSalaCine_Pelicula");

            entity.HasOne(d => d.IdSalaCineNavigation).WithMany(p => p.PeliculaSalaCines)
                .HasForeignKey(d => d.IdSalaCine)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PeliculaSalaCine_SalaCine");
        });

        modelBuilder.Entity<SalaCine>(entity =>
        {
            entity.HasKey(e => e.IdSala).HasName("PK__SalaCine__A04F9B3B2593B9AA");

            entity.ToTable("SalaCine");

            entity.Property(e => e.Estado).HasDefaultValue(1);
            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
