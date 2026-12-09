using Cines.DAL;
using Cines.Entity;
using Microsoft.EntityFrameworkCore;

namespace Cines.BLL.Services
{
    public class PeliculaActorService
    {
        private readonly CinesDbContext _context;

        public PeliculaActorService(CinesDbContext context)
        {
            _context = context;
        }

        public async Task<List<PeliculaActor>> ObtenerTodosAsync()
        {
            return await _context.PeliculaActores
                .AsNoTracking()
                .Include(pa => pa.Pelicula)
                .Include(pa => pa.Actor)
                .ToListAsync();
        }

        public async Task AgregarAsync(int peliculaId, int actorId)
        {
            if (peliculaId <= 0 || actorId <= 0)
                throw new Exception(
                    "Debes seleccionar una película y un actor.");

            bool peliculaExiste = await _context.Peliculas
                .AnyAsync(p => p.PeliculaId == peliculaId);

            bool actorExiste = await _context.Actores
                .AnyAsync(a => a.ActorId == actorId);

            if (!peliculaExiste || !actorExiste)
                throw new Exception(
                    "La película o el actor seleccionado no existe.");

            bool existe = await _context.PeliculaActores
                .AnyAsync(pa =>
                    pa.PeliculaId == peliculaId &&
                    pa.ActorId == actorId);

            if (existe)
                throw new Exception(
                    "Este actor ya está asociado a la película.");

            // Validar el máximo de tres protagonistas
            int cantidad = await _context.PeliculaActores
                .CountAsync(pa => pa.PeliculaId == peliculaId);

            if (cantidad >= 3)
            {
                throw new Exception(
                    "Una película puede tener un máximo de tres protagonistas.");
            }

            var relacion = new PeliculaActor
            {
                PeliculaId = peliculaId,
                ActorId = actorId
            };

            await _context.PeliculaActores.AddAsync(relacion);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int peliculaId, int actorId)
        {
            var relacion = await _context.PeliculaActores
                .FindAsync(peliculaId, actorId);

            if (relacion == null)
                throw new Exception("La relación no existe.");

            _context.PeliculaActores.Remove(relacion);

            await _context.SaveChangesAsync();
        }
    }
}