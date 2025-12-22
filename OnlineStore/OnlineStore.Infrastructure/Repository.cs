using Microsoft.EntityFrameworkCore;

namespace OnlineStore.Infrastructure
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task Update(T entity);
        Task Delete(T entity);
    }

    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly OnlineStoreContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(OnlineStoreContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public async Task Update(T entity) => _context.Entry(entity).State = EntityState.Modified;
        public async Task Delete(T entity) => _dbSet.Remove(entity);
    }
}