using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Restaurant.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Restaurant.Common
{
    public class CrudServiceAsyncModel<T> : ICrudServiceAsyncModel<T> where T : class
    {
        private readonly IRepository<T> _repository;
        private readonly RestaurantContext _context;

        public CrudServiceAsyncModel(IRepository<T> repository, RestaurantContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<bool> CreateAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            try
            {
                await _repository.AddAsync(element);
                await SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            // Використовуємо перевантажений метод GetByIdAsync з Guid
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            if (page < 0)
                throw new ArgumentException("Номер сторінки не може бути від'ємним", nameof(page));
            if (amount <= 0)
                throw new ArgumentException("Кількість елементів має бути більше нуля", nameof(amount));

            var all = await _repository.GetAllAsync();
            return all.Skip(page * amount).Take(amount);
        }

        public async Task<bool> UpdateAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            try
            {
                await _repository.Update(element);
                await SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            try
            {
                await _repository.Delete(element);
                await SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка збереження: {ex.Message}");
                return false;
            }
        }
    }
}