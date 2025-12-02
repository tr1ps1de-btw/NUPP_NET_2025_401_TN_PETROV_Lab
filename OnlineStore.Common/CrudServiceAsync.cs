using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
    {
        private readonly List<T> _items;
        private readonly string _filePath;
        // SemaphoreSlim - ідеальний варіант для асинхронних блокувань (аналог lock для async/await)
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public CrudServiceAsync(string filePath)
        {
            _items = new List<T>();
            _filePath = filePath;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                _items.Add(element);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items.FirstOrDefault(x => x.Id == id);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                // Повертаємо копію, щоб уникнути помилок при модифікації колекції ззовні
                return new List<T>(_items);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items
                    .Skip((page - 1) * amount)
                    .Take(amount)
                    .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                var index = _items.FindIndex(x => x.Id == element.Id);
                if (index == -1) return false;

                _items[index] = element;
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> RemoveAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items.Remove(element);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> SaveAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };

                // ВИПРАВЛЕННЯ: використовуємо традиційний блок using (C# 7.3 compatible)
                using (FileStream createStream = File.Create(_filePath))
                {
                    await JsonSerializer.SerializeAsync(createStream, _items, options);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Реалізація IEnumerable (синхронна, як вимагає інтерфейс)
        public IEnumerator<T> GetEnumerator()
        {
            // Увага: цей метод не є потокобезпечним без блокування, 
            // але IEnumerable не підтримує async.
            // Для надійності краще використовувати ReadAllAsync().
            return _items.ToList().GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
