using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class CineService
    {
        private readonly IRepository<Cine> _repository;

        public CineService(IRepository<Cine> repository)
        {
            _repository = repository;
        }

        public async Task<List<Cine>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Cine?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Cine cine)
        {
            ValidarCine(cine);
            await _repository.AddAsync(cine);
        }

        public async Task ActualizarAsync(Cine cine)
        {
            ValidarCine(cine);
            await _repository.UpdateAsync(cine);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private void ValidarCine(Cine cine)
        {
            if (string.IsNullOrWhiteSpace(cine.Nombre))
                throw new Exception("El nombre del cine es obligatorio.");

            if (string.IsNullOrWhiteSpace(cine.Calle))
                throw new Exception("La calle es obligatoria.");

            if (string.IsNullOrWhiteSpace(cine.Numero))
                throw new Exception("El número del establecimiento es obligatorio.");

            if (string.IsNullOrWhiteSpace(cine.Telefono))
                throw new Exception("El teléfono es obligatorio.");
        }
    }
}
