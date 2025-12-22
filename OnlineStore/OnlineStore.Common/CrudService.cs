using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Infrastructure;
using OnlineStore.Infrastructure.Models;

namespace OnlineStore.Common
{
    public class CrudServiceAsync<T> where T : class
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

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Назва методу тепер точно ReadAllAsync
        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            await _repository.Update(entity);
            return await SaveAsync();
        }

        public async Task<bool> DeleteAsync(T entity)
        {
            await _repository.Delete(entity);
            return await SaveAsync();
        }

        private async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}