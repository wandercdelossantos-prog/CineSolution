namespace Cines.Entity
{
    public class Pase
    {
        public int PaseId { get; set; }

        public int PeliculaId { get; set; }

        public int SalaId { get; set; }

        public DateTime FechaHora { get; set; }

        public Pelicula Pelicula { get; set; } = null!;

        public Sala Sala { get; set; } = null!;
    }
}