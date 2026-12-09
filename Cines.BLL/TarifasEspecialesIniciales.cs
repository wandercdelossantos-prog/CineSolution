using Cines.Entity;
using Microsoft.EntityFrameworkCore;

namespace Cines.DAL
{
    public static class TarifasEspecialesIniciales
    {
        public static async Task CargarAsync(CinesDbContext context)
        {
            var tarifasEspeciales = new[]
            {
                new { Tipo = "Día del Espectador", Precio = 200m },
                new { Tipo = "Jubilados", Precio = 225m },
                new { Tipo = "Estudiantes", Precio = 275m },
                new { Tipo = "Festivos y Vísperas", Precio = 400m }
            };

            var cines = await context.Cines.ToListAsync();

            foreach (var cine in cines)
            {
                foreach (var tarifa in tarifasEspeciales)
                {
                    bool existe = await context.Tarifas.AnyAsync(t =>
                        t.CineId == cine.CineId &&
                        t.Tipo == tarifa.Tipo);

                    if (!existe)
                    {
                        context.Tarifas.Add(new Tarifa
                        {
                            CineId = cine.CineId,
                            Tipo = tarifa.Tipo,
                            Precio = tarifa.Precio
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}