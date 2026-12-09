using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class TarifaService
    {
        private readonly IRepository<Tarifa> _repository;

        public TarifaService(IRepository<Tarifa> repository)
        {
            _repository = repository;
        }

        public async Task<List<Tarifa>> ObtenerTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Tarifa?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Tarifa tarifa)
        {
            ValidarTarifa(tarifa);
            await _repository.AddAsync(tarifa);
        }

        public async Task ActualizarAsync(Tarifa tarifa)
        {
            ValidarTarifa(tarifa);
            await _repository.UpdateAsync(tarifa);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private void ValidarTarifa(Tarifa tarifa)
        {
            if (tarifa.CineId <= 0)
                throw new Exception("Debes seleccionar un cine.");

            if (string.IsNullOrWhiteSpace(tarifa.Tipo))
                throw new Exception("El tipo de tarifa es obligatorio.");

            if (tarifa.Precio <= 0)
                throw new Exception("El precio debe ser mayor que cero.");
        }
    }
}