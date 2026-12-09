namespace Cines.Entity
{
    public class Tarifa
    {
        public int TarifaId { get; set; }

        public int CineId { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public Cine Cine { get; set; } = null!;
    }
}