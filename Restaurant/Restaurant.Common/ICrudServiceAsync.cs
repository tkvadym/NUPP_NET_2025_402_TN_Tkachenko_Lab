using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.Common
{

    // Асинхронний інтерфейс для CRUD операцій з підтримкою IEnumerable
    public interface ICrudServiceAsync<T> : IEnumerable<T>
    {

        // Створити новий елемент
        Task<bool> CreateAsync(T element);
        // Прочитати елемент за ID
        Task<T> ReadAsync(Guid id);
        // Прочитати всі елементи
        Task<IEnumerable<T>> ReadAllAsync();
        // Прочитати елементи з пагінацією
        Task<IEnumerable<T>> ReadAllAsync(int page, int amount);
        // Оновити елемен
        Task<bool> UpdateAsync(T element);

        // Видалити елемент
        Task<bool> RemoveAsync(T element);
        // Зберегти дані у файл
        Task<bool> SaveAsync();
    }
}