namespace Cines.Entity
{
    public class Pelicula
    {
        public int PeliculaId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Director { get; set; } = string.Empty;

        public string Genero { get; set; } = string.Empty;

        public string Clasificacion { get; set; } = string.Empty;

        public int DuracionMinutos { get; set; }

        public ICollection<Pase> Pases { get; set; } = new List<Pase>();
    }
}