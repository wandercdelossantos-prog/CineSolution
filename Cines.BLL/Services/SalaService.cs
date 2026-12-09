using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class SalaService
    {
        private readonly IRepository<Sala> _repository;

        public SalaService(IRepository<Sala> repository)
        {
            _repository = repository;
        }

        public async Task<List<Sala>> ObtenerTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Sala?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Sala sala)
        {
            ValidarSala(sala);
            await _repository.AddAsync(sala);
        }

        public async Task ActualizarAsync(Sala sala)
        {
            ValidarSala(sala);
            await _repository.UpdateAsync(sala);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private void ValidarSala(Sala sala)
        {
            if (string.IsNullOrWhiteSpace(sala.Nombre))
                throw new Exception("El nombre de la sala es obligatorio.");

            if (sala.Capacidad <= 0)
                throw new Exception("La capacidad debe ser mayor que cero.");

            if (sala.CineId <= 0)
                throw new Exception("Debes seleccionar un cine.");
        }
    }
}