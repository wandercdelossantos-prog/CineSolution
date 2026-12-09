namespace Cines.Entity
{
    public class Actor
    {
        public int ActorId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public ICollection<PeliculaActor> Peliculas { get; set; }
            = new List<PeliculaActor>();
    }
}