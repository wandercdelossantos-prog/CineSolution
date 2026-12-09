namespace Cines.Entity
{
    public class Sala
    {
        public int SalaId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int Capacidad { get; set; }

        public int CineId { get; set; }

        public Cine Cine { get; set; } = null!;
    }
}