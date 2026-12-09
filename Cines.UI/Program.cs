using Cines.DAL;
using Cines.IOC;
using Microsoft.Extensions.DependencyInjection;

namespace Cines.UI
{
    internal static class Program
    {
        [STAThread]
        static async Task Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            services.AddCinesServices();

            // Registrar formularios
            services.AddScoped<Form1>();
            services.AddScoped<FrmPeliculas>();
            services.AddScoped<FrmCines>();
            services.AddScoped<FrmSalas>();
            services.AddScoped<FrmActores>();
            services.AddScoped<FrmTarifas>();
            services.AddScoped<FrmFunciones>();
            services.AddScoped<FrmPeliculaActores>();
            services.AddScoped<FrmCartelera>();

            using var serviceProvider =
                services.BuildServiceProvider();

            using var scope =
                serviceProvider.CreateScope();

            try
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<CinesDbContext>();

                // Cines, películas, salas y funciones
                await DatosIniciales.CargarAsync(context);

                // Actores y funciones adicionales
                await DatosComplementarios.CargarAsync(context);

                // Tarifas especiales
                await TarifasEspecialesIniciales.CargarAsync(context);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar datos:\n\n" + ex.Message,
                    "CineSolution",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            var formulario = scope.ServiceProvider
                .GetRequiredService<Form1>();

            Application.Run(formulario);
        }
    }
}