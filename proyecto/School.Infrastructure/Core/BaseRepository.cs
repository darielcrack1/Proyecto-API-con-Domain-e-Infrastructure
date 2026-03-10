using Microsoft.EntityFrameworkCore;
using School.Infrastructure.Context;

namespace School.Infrastructure.Core
{
    public class BaseRepository<T>(SchoolContext context) where T : class
    {
        protected readonly SchoolContext _context = context;
#pragma warning disable CS8601 // Posible asignación de referencia nula

        protected Microsoft.EntityFrameworkCore.DbSet<T> DbSet { get; } = context.Set<T>();
#pragma warning restore CS8601 // Posible asignación de referencia nula

        public async Task<List<T>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<T?> GetById(int id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task Add(T entity)
        {
            await DbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
    }
}