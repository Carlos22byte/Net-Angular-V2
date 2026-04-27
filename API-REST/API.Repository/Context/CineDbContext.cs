using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Repository.Context
{
    public class CineDbContext : DbContext
    {
        public CineDbContext(DbContextOptions<CineDbContext> options) : base(options) { }

        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<SalaCine> SalasCine { get; set; }
        public DbSet<PeliculaSalaCine> PeliculaSalaCines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PeliculaSalaCine>()
                .HasKey(ps => new { ps.IdPelicula, ps.IdPeliculaSala });

            modelBuilder.Entity<SalaCine>()
                .HasKey(s => s.IdSala);

            modelBuilder.Entity<Pelicula>()
                .HasKey(p => p.IdPelicula);

        }

    }

   
}

