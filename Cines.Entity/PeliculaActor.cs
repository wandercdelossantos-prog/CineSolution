namespace Cines.Entity
{
    public class PeliculaActor
    {
        public int PeliculaId { get; set; }

        public int ActorId { get; set; }

        public Pelicula Pelicula { get; set; } = null!;

        public Actor Actor { get; set; } = null!;
    }
}