using Cines.Entity;
using Microsoft.EntityFrameworkCore;

namespace Cines.DAL
{
    public static class DatosComplementarios
    {
        public static async Task CargarAsync(CinesDbContext context)
        {
            // Repartos verificados de películas.
            // Se conservan las asociaciones existentes.

            var repartos = new Dictionary<string, string[]>
            {
                ["Titanic (1997)"] = new[]
                {
                    "Leonardo DiCaprio",
                    "Kate Winslet"
                },

                ["The Cat in the Hat"] = new[]
                {
                    "Bill Hader",
                    "Quinta Brunson"
                },

                ["Charlie the Wonderdog"] = new[]
                {
                    "Owen Wilson",
                    "Tabitha St. Germain"
                },

                ["Hexed"] = new[]
                {
                    "Hailee Steinfeld",
                    "Rashida Jones",
                    "Jodie Foster"
                },

                ["Violent Night 2"] = new[]
                {
                    "David Harbour",
                    "Kristen Bell"
                },

                ["The Hunger Games: Sunrise on the Reaping"] = new[]
                {
                    "Joseph Zada",
                    "Mckenna Grace"
                }
            };

            // Funciones adicionales publicadas para el 06/12/2026.
            // Los números de sala siguen siendo de demostración.

            var funciones = new[]
            {
                (
                    Cine: "Caribbean Cinemas Ágora Mall",
                    Pelicula: "La Esquina Ta en Candela",
                    Sala: "Sala 1",
                    Hora: 21,
                    Minuto: 35
                ),

                (
                    Cine: "Caribbean Cinemas Ágora Mall",
                    Pelicula: "The Cat in the Hat",
                    Sala: "Sala 4",
                    Hora: 16,
                    Minuto: 40
                ),

                (
                    Cine: "Caribbean Cinemas Galería 360",
                    Pelicula: "The Cat in the Hat",
                    Sala: "Sala 1",
                    Hora: 15,
                    Minuto: 35
                ),

                (
                    Cine: "Caribbean Cinemas Galería 360",
                    Pelicula: "Charlie the Wonderdog",
                    Sala: "Sala 2",
                    Hora: 16,
                    Minuto: 10
                ),

                (
                    Cine: "Caribbean Cinemas Sambil",
                    Pelicula: "Charlie the Wonderdog",
                    Sala: "Sala 1",
                    Hora: 16,
                    Minuto: 10
                ),

                (
                    Cine: "Caribbean Cinemas Sambil",
                    Pelicula: "The Cat in the Hat",
                    Sala: "Sala 3",
                    Hora: 18,
                    Minuto: 20
                ),

                (
                    Cine: "Caribbean Cinemas Plaza Internacional Santiago",
                    Pelicula: "La Niña Que Salvo la Navidad",
                    Sala: "Sala 1",
                    Hora: 15,
                    Minuto: 10
                ),

                (
                    Cine: "Caribbean Cinemas Plaza Internacional Santiago",
                    Pelicula: "The Cat in the Hat",
                    Sala: "Sala 4",
                    Hora: 16,
                    Minuto: 15
                ),

                (
                    Cine: "Caribbean Cinemas Colinas Mall",
                    Pelicula: "Violent Night 2",
                    Sala: "Sala 1",
                    Hora: 17,
                    Minuto: 0
                ),

                (
                    Cine: "Caribbean Cinemas Colinas Mall",
                    Pelicula: "Hexed",
                    Sala: "Sala 2",
                    Hora: 15,
                    Minuto: 50
                )
            };

            await using var transaccion =
                await context.Database.BeginTransactionAsync();

            // Registrar actores y asociaciones.

            foreach (var reparto in repartos)
            {
                var pelicula = await context.Peliculas
                    .FirstOrDefaultAsync(p =>
                        p.Titulo == reparto.Key);

                if (pelicula == null)
                    continue;

                foreach (var nombreActor in reparto.Value)
                {
                    var actor = await context.Actores
                        .FirstOrDefaultAsync(a =>
                            a.Nombre == nombreActor);

                    if (actor == null)
                    {
                        actor = new Actor
                        {
                            Nombre = nombreActor
                        };

                        context.Actores.Add(actor);
                        await context.SaveChangesAsync();
                    }

                    bool existeRelacion =
                        await context.PeliculaActores.AnyAsync(pa =>
                            pa.PeliculaId == pelicula.PeliculaId &&
                            pa.ActorId == actor.ActorId);

                    if (!existeRelacion)
                    {
                        context.PeliculaActores.Add(
                            new PeliculaActor
                            {
                                PeliculaId = pelicula.PeliculaId,
                                ActorId = actor.ActorId
                            });

                        await context.SaveChangesAsync();
                    }
                }
            }

            // Agregar funciones adicionales sin duplicados.

            var fecha = new DateTime(2026, 12, 6);

            foreach (var dato in funciones)
            {
                var cine = await context.Cines
                    .FirstOrDefaultAsync(c =>
                        c.Nombre == dato.Cine);

                var pelicula = await context.Peliculas
                    .FirstOrDefaultAsync(p =>
                        p.Titulo == dato.Pelicula);

                if (cine == null || pelicula == null)
                    continue;

                var sala = await context.Salas
                    .FirstOrDefaultAsync(s =>
                        s.CineId == cine.CineId &&
                        s.Nombre == dato.Sala);

                if (sala == null)
                    continue;

                var fechaHora = fecha
                    .AddHours(dato.Hora)
                    .AddMinutes(dato.Minuto);

                bool existe = await context.Pases
                    .AnyAsync(p =>
                        p.PeliculaId == pelicula.PeliculaId &&
                        p.SalaId == sala.SalaId &&
                        p.FechaHora == fechaHora);

                if (!existe)
                {
                    // Evitar conflictos con funciones existentes
                    // en la misma sala.
                    var pasesSala = await context.Pases
                        .Where(p => p.SalaId == sala.SalaId)
                        .ToListAsync();

                    bool conflicto = false;

                    foreach (var pase in pasesSala)
                    {
                        var peliculaExistente =
                            await context.Peliculas.FindAsync(
                                pase.PeliculaId);

                        if (peliculaExistente == null)
                            continue;

                        var finExistente =
                            pase.FechaHora.AddMinutes(
                                peliculaExistente.DuracionMinutos);

                        var finNuevo =
                            fechaHora.AddMinutes(
                                pelicula.DuracionMinutos);

                        if (fechaHora < finExistente &&
                            finNuevo > pase.FechaHora)
                        {
                            conflicto = true;
                            break;
                        }
                    }

                    if (!conflicto)
                    {
                        context.Pases.Add(new Pase
                        {
                            PeliculaId = pelicula.PeliculaId,
                            SalaId = sala.SalaId,
                            FechaHora = fechaHora
                        });

                        await context.SaveChangesAsync();
                    }
                }
            }

            await transaccion.CommitAsync();
        }
    }
}