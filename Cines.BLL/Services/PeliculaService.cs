using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class PeliculaService
    {
        private readonly IRepository<Pelicula> _repository;

        public PeliculaService(IRepository<Pelicula> repository)
        {
            _repository = repository;
        }

        public async Task<List<Pelicula>> ObtenerTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Pelicula?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Pelicula pelicula)
        {
            ValidarPelicula(pelicula);
            await _repository.AddAsync(pelicula);
        }

        public async Task ActualizarAsync(Pelicula pelicula)
        {
            ValidarPelicula(pelicula);
            await _repository.UpdateAsync(pelicula);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private void ValidarPelicula(Pelicula pelicula)
        {
            if (string.IsNullOrWhiteSpace(pelicula.Titulo))
                throw new Exception("El título es obligatorio.");

            if (string.IsNullOrWhiteSpace(pelicula.Director))
                throw new Exception("El director es obligatorio.");

            if (string.IsNullOrWhiteSpace(pelicula.Genero))
                throw new Exception("El género es obligatorio.");

            if (string.IsNullOrWhiteSpace(pelicula.Clasificacion))
                throw new Exception("La clasificación es obligatoria.");

            if (pelicula.DuracionMinutos <= 0)
                throw new Exception("La duración debe ser mayor que cero.");
        }
    }
}