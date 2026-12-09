using Cines.Entity;
using Microsoft.EntityFrameworkCore;

namespace Cines.DAL
{
    public class CinesDbContext : DbContext
    {
        public CinesDbContext(DbContextOptions<CinesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cine> Cines { get; set; }

        public DbSet<Sala> Salas { get; set; }

        public DbSet<Pelicula> Peliculas { get; set; }

        public DbSet<Pase> Pases { get; set; }

        public DbSet<Actor> Actores { get; set; }

        public DbSet<PeliculaActor> PeliculaActores { get; set; }

        public DbSet<Tarifa> Tarifas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clave primaria compuesta de PeliculaActor
            modelBuilder.Entity<PeliculaActor>()
                .HasKey(pa => new { pa.PeliculaId, pa.ActorId });

            // Relación entre Cine y Sala
            modelBuilder.Entity<Sala>()
                .HasOne(s => s.Cine)
                .WithMany(c => c.Salas)
                .HasForeignKey(s => s.CineId);

            // Relación entre Pase y Pelicula
            modelBuilder.Entity<Pase>()
                .HasOne(p => p.Pelicula)
                .WithMany(p => p.Pases)
                .HasForeignKey(p => p.PeliculaId);

            // Relación entre Pase y Sala
            modelBuilder.Entity<Pase>()
                .HasOne(p => p.Sala)
                .WithMany()
                .HasForeignKey(p => p.SalaId);

            // Relación entre PeliculaActor y Pelicula
            modelBuilder.Entity<PeliculaActor>()
                .HasOne(pa => pa.Pelicula)
                .WithMany()
                .HasForeignKey(pa => pa.PeliculaId);

            // Relación entre PeliculaActor y Actor
            modelBuilder.Entity<PeliculaActor>()
                .HasOne(pa => pa.Actor)
                .WithMany(a => a.Peliculas)
                .HasForeignKey(pa => pa.ActorId);

            // Relación entre Tarifa y Cine
            modelBuilder.Entity<Tarifa>()
                .HasOne(t => t.Cine)
                .WithMany()
                .HasForeignKey(t => t.CineId);

            // Configuración del precio
            modelBuilder.Entity<Tarifa>()
                .Property(t => t.Precio)
                .HasPrecision(10, 2);
        }
    }
}