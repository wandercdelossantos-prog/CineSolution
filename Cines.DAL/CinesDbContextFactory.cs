using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cines.DAL
{
    public class CinesDbContextFactory
        : IDesignTimeDbContextFactory<CinesDbContext>
    {
        public CinesDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<CinesDbContext>();

            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\ProjectModels;Database=CinesDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new CinesDbContext(optionsBuilder.Options);
        }
    }
}