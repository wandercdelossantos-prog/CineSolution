using Cines.DAL.Interfaces;
using Cines.Entity;

namespace Cines.BLL.Services
{
    public class PaseService
    {
        private readonly IRepository<Pase> _repository;
        private readonly IRepository<Pelicula> _peliculaRepository;
        private readonly IRepository<Sala> _salaRepository;

        public PaseService(
            IRepository<Pase> repository,
            IRepository<Pelicula> peliculaRepository,
            IRepository<Sala> salaRepository)
        {
            _repository = repository;
            _peliculaRepository = peliculaRepository;
            _salaRepository = salaRepository;
        }

        public async Task<List<Pase>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Pase?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AgregarAsync(Pase pase)
        {
            await ValidarPaseAsync(pase);
            await _repository.AddAsync(pase);
        }

        public async Task ActualizarAsync(Pase pase)
        {
            await ValidarPaseAsync(pase);
            await _repository.UpdateAsync(pase);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private async Task ValidarPaseAsync(Pase pase)
        {
            if (pase.PeliculaId <= 0)
                throw new Exception("Debes seleccionar una película.");

            if (pase.SalaId <= 0)
                throw new Exception("Debes seleccionar una sala.");

            var pelicula = await _peliculaRepository
                .GetByIdAsync(pase.PeliculaId);

            if (pelicula == null)
                throw new Exception("La película seleccionada no existe.");

            var sala = await _salaRepository
                .GetByIdAsync(pase.SalaId);

            if (sala == null)
                throw new Exception("La sala seleccionada no existe.");

            if (pase.FechaHora < DateTime.Now)
                throw new Exception(
                    "No puedes programar una función en una fecha pasada.");

            var pases = await _repository.GetAllAsync();

            var inicioNuevo = pase.FechaHora;
            var finNuevo = inicioNuevo.AddMinutes(
                pelicula.DuracionMinutos);

            foreach (var existente in pases)
            {
                if (existente.PaseId == pase.PaseId)
                    continue;

                if (existente.SalaId != pase.SalaId)
                    continue;

                var peliculaExistente = await _peliculaRepository
                    .GetByIdAsync(existente.PeliculaId);

                if (peliculaExistente == null)
                    continue;

                var inicioExistente = existente.FechaHora;

                var finExistente = inicioExistente.AddMinutes(
                    peliculaExistente.DuracionMinutos);

                if (inicioNuevo < finExistente &&
                    finNuevo > inicioExistente)
                {
                    throw new Exception(
                        "La sala ya tiene una función programada " +
                        "en ese horario.");
                }
            }
        }
    }
}