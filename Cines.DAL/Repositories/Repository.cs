using Cines.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cines.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly CinesDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(CinesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            var entry = _context.Entry(entity);

            var primaryKey = entry.Metadata.FindPrimaryKey();

            if (primaryKey == null)
                throw new Exception("La entidad no tiene clave primaria.");

            var keyValues = primaryKey.Properties
                .Select(p => entry.Property(p.Name).CurrentValue)
                .ToArray();

            var existingEntity = await _dbSet.FindAsync(keyValues);

            if (existingEntity == null)
                throw new Exception("El registro no existe.");

            _context.Entry(existingEntity).CurrentValues.SetValues(entity);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}