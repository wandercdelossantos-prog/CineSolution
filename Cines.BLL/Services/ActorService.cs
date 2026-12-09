using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class ActorService
    {
        private readonly IRepository<Actor> _repository;

        public ActorService(IRepository<Actor> repository)
        {
            _repository = repository;
        }

        public async Task<List<Actor>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Actor?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Actor actor)
        {
            ValidarActor(actor);
            await _repository.AddAsync(actor);
        }

        public async Task ActualizarAsync(Actor actor)
        {
            ValidarActor(actor);
            await _repository.UpdateAsync(actor);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private void ValidarActor(Actor actor)
        {
            if (string.IsNullOrWhiteSpace(actor.Nombre))
                throw new Exception("El nombre del actor es obligatorio.");
        }
    }
}
