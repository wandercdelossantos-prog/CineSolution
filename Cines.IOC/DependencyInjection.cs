using Cines.BLL.Services;
using Cines.DAL;
using Cines.DAL.Interfaces;
using Cines.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cines.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCinesServices(
            this IServiceCollection services)
        {
            services.AddDbContext<CinesDbContext>(options =>
                options.UseSqlServer(
                    @"Server=(localdb)\ProjectModels;Database=CinesDB;Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddScoped(
                typeof(IRepository<>),
                typeof(Repository<>));

            services.AddScoped<PeliculaService>();
            services.AddScoped<CineService>();
            services.AddScoped<SalaService>();
            services.AddScoped<ActorService>();
            services.AddScoped<TarifaService>();
            services.AddScoped<PaseService>();
            services.AddScoped<PeliculaActorService>();

            return services;
        }
    }
}