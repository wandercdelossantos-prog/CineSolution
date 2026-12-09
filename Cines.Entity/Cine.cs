namespace Cines.Entity
{
    public class Cine
    {
        public int CineId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Calle { get; set; } = string.Empty;

        public string Numero { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public ICollection<Sala> Salas { get; set; } = new List<Sala>();
    }
}