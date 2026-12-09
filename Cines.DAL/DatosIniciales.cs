using Cines.Entity;
using Microsoft.EntityFrameworkCore;

namespace Cines.DAL
{
    public static class DatosIniciales
    {
        public static async Task CargarAsync(CinesDbContext context)
        {
            // Datos de demostración académica.
            // Carteleras de referencia: 06/12/2026.
            // Salas, capacidades y tarifas: estimadas.
            // No representa una sincronización en tiempo real.

            var fecha = new DateTime(2026, 12, 6);

            var cines = new[]
            {
                new
                {
                    Nombre = "Caribbean Cinemas Ágora Mall",
                    Calle = "Av. Abraham Lincoln, Santo Domingo",
                    Numero = "S/N",
                    Telefono = "No disponible",
                    Precio = 325m
                },
                new
                {
                    Nombre = "Caribbean Cinemas Galería 360",
                    Calle = "Av. John F. Kennedy, Santo Domingo",
                    Numero = "S/N",
                    Telefono = "No disponible",
                    Precio = 375m
                },
                new
                {
                    Nombre = "Caribbean Cinemas Sambil",
                    Calle = "Av. John F. Kennedy, Santo Domingo",
                    Numero = "S/N",
                    Telefono = "No disponible",
                    Precio = 350m
                },
                new
                {
                    Nombre = "Caribbean Cinemas Plaza Internacional Santiago",
                    Calle = "Av. Juan Pablo Duarte, Santiago",
                    Numero = "S/N",
                    Telefono = "No disponible",
                    Precio = 350m
                },
                new
                {
                    Nombre = "Caribbean Cinemas Colinas Mall",
                    Calle = "Av. 27 de Febrero, Santiago",
                    Numero = "S/N",
                    Telefono = "No disponible",
                    Precio = 350m
                }
            };

            // Fichas descriptivas para la demostración.
            // Duraciones y clasificaciones aproximadas.

            var peliculas = new[]
            {
                new
                {
                    Titulo = "La Esquina Ta en Candela",
                    Director = "No especificado",
                    Genero = "Comedia",
                    Clasificacion = "PG-13",
                    Duracion = 100
                },
                new
                {
                    Titulo = "La Niña Que Salvo la Navidad",
                    Director = "No especificado",
                    Genero = "Familiar",
                    Clasificacion = "PG",
                    Duracion = 95
                },
                new
                {
                    Titulo = "Hexed",
                    Director = "No especificado",
                    Genero = "Fantasía",
                    Clasificacion = "PG-13",
                    Duracion = 105
                },
                new
                {
                    Titulo = "The Cat in the Hat",
                    Director = "No especificado",
                    Genero = "Animación",
                    Clasificacion = "PG",
                    Duracion = 95
                },
                new
                {
                    Titulo = "Charlie the Wonderdog",
                    Director = "No especificado",
                    Genero = "Animación",
                    Clasificacion = "PG",
                    Duracion = 90
                },
                new
                {
                    Titulo = "Violent Night 2",
                    Director = "No especificado",
                    Genero = "Acción",
                    Clasificacion = "R",
                    Duracion = 110
                },
                new
                {
                    Titulo = "The Hunger Games: Sunrise on the Reaping",
                    Director = "No especificado",
                    Genero = "Ciencia ficción",
                    Clasificacion = "PG-13",
                    Duracion = 140
                },
                new
                {
                    Titulo = "Godzilla Minus Zero",
                    Director = "No especificado",
                    Genero = "Ciencia ficción",
                    Clasificacion = "PG-13",
                    Duracion = 125
                },
                new
                {
                    Titulo = "Victorian Psycho",
                    Director = "No especificado",
                    Genero = "Suspenso",
                    Clasificacion = "R",
                    Duracion = 105
                },
                new
                {
                    Titulo = "Focker in Law",
                    Director = "No especificado",
                    Genero = "Comedia",
                    Clasificacion = "PG-13",
                    Duracion = 105
                }
            };

            // Cinco funciones por cine.
            // Los números de sala son simulados.
            // Los horarios proceden de carteleras publicadas.

            var funciones = new[]
            {
                // Ágora Mall
                (Cine: 0, Pelicula: "La Esquina Ta en Candela",
                    Sala: 1, Hora: 17, Minuto: 15),

                (Cine: 0, Pelicula: "La Niña Que Salvo la Navidad",
                    Sala: 2, Hora: 15, Minuto: 10),

                (Cine: 0, Pelicula: "Hexed",
                    Sala: 3, Hora: 18, Minuto: 20),

                (Cine: 0, Pelicula: "The Cat in the Hat",
                    Sala: 4, Hora: 19, Minuto: 10),

                (Cine: 0, Pelicula: "Violent Night 2",
                    Sala: 5, Hora: 21, Minuto: 10),

                // Galería 360
                (Cine: 1, Pelicula: "The Cat in the Hat",
                    Sala: 1, Hora: 18, Minuto: 5),

                (Cine: 1, Pelicula: "Charlie the Wonderdog",
                    Sala: 2, Hora: 18, Minuto: 25),

                (Cine: 1, Pelicula: "La Esquina Ta en Candela",
                    Sala: 3, Hora: 19, Minuto: 20),

                (Cine: 1, Pelicula: "Hexed",
                    Sala: 4, Hora: 17, Minuto: 50),

                (Cine: 1, Pelicula: "Focker in Law",
                    Sala: 5, Hora: 19, Minuto: 0),

                // Sambil
                (Cine: 2, Pelicula: "Charlie the Wonderdog",
                    Sala: 1, Hora: 18, Minuto: 20),

                (Cine: 2, Pelicula: "La Esquina Ta en Candela",
                    Sala: 2, Hora: 17, Minuto: 5),

                (Cine: 2, Pelicula: "The Cat in the Hat",
                    Sala: 3, Hora: 16, Minuto: 0),

                (Cine: 2, Pelicula: "Hexed",
                    Sala: 4, Hora: 18, Minuto: 25),

                (Cine: 2, Pelicula: "Violent Night 2",
                    Sala: 5, Hora: 19, Minuto: 10),

                // Plaza Internacional Santiago
                (Cine: 3, Pelicula: "La Niña Que Salvo la Navidad",
                    Sala: 1, Hora: 19, Minuto: 20),

                (Cine: 3, Pelicula: "La Esquina Ta en Candela",
                    Sala: 2, Hora: 17, Minuto: 15),

                (Cine: 3, Pelicula: "Charlie the Wonderdog",
                    Sala: 3, Hora: 18, Minuto: 25),

                (Cine: 3, Pelicula: "The Cat in the Hat",
                    Sala: 4, Hora: 18, Minuto: 40),

                (Cine: 3, Pelicula: "Violent Night 2",
                    Sala: 5, Hora: 19, Minuto: 20),

                // Colinas Mall
                (Cine: 4, Pelicula: "Violent Night 2",
                    Sala: 1, Hora: 19, Minuto: 20),

                (Cine: 4, Pelicula: "Hexed",
                    Sala: 2, Hora: 18, Minuto: 15),

                (Cine: 4, Pelicula: "Charlie the Wonderdog",
                    Sala: 3, Hora: 16, Minuto: 0),

                (Cine: 4, Pelicula: "Victorian Psycho",
                    Sala: 4, Hora: 19, Minuto: 0),

                (Cine: 4, Pelicula: "La Esquina Ta en Candela",
                    Sala: 5, Hora: 17, Minuto: 10)
            };

            await using var transaccion =
                await context.Database.BeginTransactionAsync();

            // Registrar o completar los cines.

            foreach (var dato in cines)
            {
                var cine = await context.Cines
                    .FirstOrDefaultAsync(c => c.Nombre == dato.Nombre);

                if (cine == null)
                {
                    cine = new Cine
                    {
                        Nombre = dato.Nombre,
                        Calle = dato.Calle,
                        Numero = dato.Numero,
                        Telefono = dato.Telefono
                    };

                    context.Cines.Add(cine);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(cine.Calle))
                        cine.Calle = dato.Calle;

                    if (string.IsNullOrWhiteSpace(cine.Numero))
                        cine.Numero = dato.Numero;

                    if (string.IsNullOrWhiteSpace(cine.Telefono))
                        cine.Telefono = dato.Telefono;
                }
            }

            await context.SaveChangesAsync();

            // Registrar o completar las películas.

            foreach (var dato in peliculas)
            {
                var pelicula = await context.Peliculas
                    .FirstOrDefaultAsync(p => p.Titulo == dato.Titulo);

                if (pelicula == null)
                {
                    pelicula = new Pelicula
                    {
                        Titulo = dato.Titulo,
                        Director = dato.Director,
                        Genero = dato.Genero,
                        Clasificacion = dato.Clasificacion,
                        DuracionMinutos = dato.Duracion
                    };

                    context.Peliculas.Add(pelicula);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(pelicula.Director))
                        pelicula.Director = dato.Director;

                    if (string.IsNullOrWhiteSpace(pelicula.Genero))
                        pelicula.Genero = dato.Genero;

                    if (string.IsNullOrWhiteSpace(pelicula.Clasificacion))
                        pelicula.Clasificacion = dato.Clasificacion;

                    if (pelicula.DuracionMinutos <= 0)
                        pelicula.DuracionMinutos = dato.Duracion;
                }
            }

            await context.SaveChangesAsync();

            // Crear cinco salas por establecimiento.

            foreach (var dato in cines)
            {
                var cine = await context.Cines
                    .FirstAsync(c => c.Nombre == dato.Nombre);

                for (int numero = 1; numero <= 5; numero++)
                {
                    string nombreSala = $"Sala {numero}";

                    bool existe = await context.Salas.AnyAsync(s =>
                        s.CineId == cine.CineId &&
                        s.Nombre == nombreSala);

                    if (!existe)
                    {
                        context.Salas.Add(new Sala
                        {
                            CineId = cine.CineId,
                            Nombre = nombreSala,
                            Capacidad = numero == 5 ? 80 : 120
                        });
                    }
                }
            }

            await context.SaveChangesAsync();

            // Tarifas estimadas para la demostración.

            foreach (var dato in cines)
            {
                var cine = await context.Cines
                    .FirstAsync(c => c.Nombre == dato.Nombre);

                var tarifas = new[]
                {
                    (Tipo: "General", Precio: dato.Precio),
                    (Tipo: "Infantil", Precio: 250m),
                    (Tipo: "VIP", Precio: 600m)
                };

                foreach (var tarifa in tarifas)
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

            // Registrar las funciones.
            // También reutiliza funciones de la carga anterior
            // para evitar duplicar la misma película y horario.

            foreach (var dato in funciones)
            {
                var cine = await context.Cines
                    .FirstAsync(c =>
                        c.Nombre == cines[dato.Cine].Nombre);

                var pelicula = await context.Peliculas
                    .FirstAsync(p => p.Titulo == dato.Pelicula);

                var sala = await context.Salas.FirstAsync(s =>
                    s.CineId == cine.CineId &&
                    s.Nombre == $"Sala {dato.Sala}");

                var fechaHora = fecha.AddHours(dato.Hora)
                                     .AddMinutes(dato.Minuto);

                var pasesDelCine = await context.Pases
                    .Include(p => p.Sala)
                    .Where(p =>
                        p.PeliculaId == pelicula.PeliculaId &&
                        p.FechaHora == fechaHora &&
                        p.Sala.CineId == cine.CineId)
                    .ToListAsync();

                if (pasesDelCine.Count == 0)
                {
                    context.Pases.Add(new Pase
                    {
                        PeliculaId = pelicula.PeliculaId,
                        SalaId = sala.SalaId,
                        FechaHora = fechaHora
                    });
                }
                else
                {
                    // Si la función proviene de la primera carga,
                    // sustituir su sala técnica por una numerada.
                    foreach (var pase in pasesDelCine)
                    {
                        if (pase.Sala.Nombre ==
                            "Sala no especificada (importación)")
                        {
                            pase.SalaId = sala.SalaId;
                        }
                    }
                }
            }

            await context.SaveChangesAsync();

            // Eliminar únicamente las salas técnicas que
            // quedaron sin funciones asociadas.

            var salasTecnicas = await context.Salas
                .Where(s =>
                    s.Nombre == "Sala no especificada (importación)")
                .ToListAsync();

            foreach (var sala in salasTecnicas)
            {
                bool tieneFunciones = await context.Pases
                    .AnyAsync(p => p.SalaId == sala.SalaId);

                if (!tieneFunciones)
                    context.Salas.Remove(sala);
            }

            await context.SaveChangesAsync();

            await transaccion.CommitAsync();
        }
    }
}