using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineStore.Infrastructure;

namespace OnlineStore.Common
{
    // ОБОВ'ЯЗКОВО додаємо цей інтерфейс
    public interface ICrudServiceAsync<T>
    {
        Task<bool> CreateAsync(T element);
        Task<T?> ReadAsync(int id); // У завданні ReadAsync
        Task<IEnumerable<T>> ReadAllAsync();
        Task<bool> UpdateAsync(T element);
        Task<bool> RemoveAsync(T element); // У завданні RemoveAsync
        Task<bool> SaveAsync();
    }

    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly IRepository<T> _repository;
        private readonly OnlineStoreContext _context;

        public CrudServiceAsync(IRepository<T> repository, OnlineStoreContext context)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> CreateAsync(T entity)
        {
            await _repository.AddAsync(entity);
            return await SaveAsync();
        }

        public async Task<T?> ReadAsync(int id) // Змінив назву для відповідності інтерфейсу
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            await _repository.Update(entity);
            return await SaveAsync();
        }

        public async Task<bool> RemoveAsync(T entity) // Змінив назву для відповідності інтерфейсу
        {
            await _repository.Delete(entity);
            return await SaveAsync();
        }

        public async Task<bool> SaveAsync() // Зробив public для інтерфейсу
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}