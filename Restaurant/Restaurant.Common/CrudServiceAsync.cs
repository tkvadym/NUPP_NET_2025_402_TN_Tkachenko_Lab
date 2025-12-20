using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Restaurant.Common
{

    // Thread-safe асинхронний CRUD сервіс з підтримкою пагінації
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : MenuItem
    {
        // Thread-safe колекція
        private readonly ConcurrentDictionary<Guid, T> _items;

        // Шлях до файлу для збереження
        public string FilePath { get; set; }

        // Примітиви синхронізації
        private readonly SemaphoreSlim _semaphore;
        private readonly SemaphoreSlim _fileSemaphore; // Для операцій з файлами
        private readonly AutoResetEvent _autoResetEvent;

        // Лічильник операцій для демонстрації
        private int _operationCounter = 0;

        public CrudServiceAsync(string filePath = null)
        {
            _items = new ConcurrentDictionary<Guid, T>();
            FilePath = filePath;

            // Ініціалізація примітивів синхронізації
            _semaphore = new SemaphoreSlim(5, 5); // Дозволяємо до 5 одночасних операцій
            _fileSemaphore = new SemaphoreSlim(1, 1); // Тільки 1 операція з файлами
            _autoResetEvent = new AutoResetEvent(true);
        }

        // Створити новий елемент (thread-safe)
        public async Task<bool> CreateAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            // Використовуємо Semaphore для обмеження одночасних операцій
            await _semaphore.WaitAsync();
            try
            {
                bool result = _items.TryAdd(element.Id, element);
                if (result)
                {
                    Interlocked.Increment(ref _operationCounter);
                }
                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }


        // Прочитати елемент за ID
        public async Task<T> ReadAsync(Guid id)
        {
            return await Task.Run(() =>
            {
                _items.TryGetValue(id, out T item);
                return item;
            });
        }


        // Прочитати всі елементи
        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await Task.Run(() => _items.Values.ToList());
        }


        // Прочитати елементи з пагінацією
        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            if (page < 0)
                throw new ArgumentException("Номер сторінки не може бути від'ємним", nameof(page));
            if (amount <= 0)
                throw new ArgumentException("Кількість елементів має бути більше нуля", nameof(amount));

            return await Task.Run(() =>
            {
                return _items.Values
                    .Skip(page * amount)
                    .Take(amount)
                    .ToList();
            });
        }


        // Оновити елемент
        public async Task<bool> UpdateAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            // Використовуємо AutoResetEvent для демонстрації
            await Task.Run(() => _autoResetEvent.WaitOne());
            try
            {
                if (_items.ContainsKey(element.Id))
                {
                    _items[element.Id] = element;
                    Interlocked.Increment(ref _operationCounter);
                    return true;
                }
                return false;
            }
            finally
            {
                _autoResetEvent.Set();
            }
        }


        // Видалити елемент
        public async Task<bool> RemoveAsync(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            await _semaphore.WaitAsync();
            try
            {
                bool result = _items.TryRemove(element.Id, out _);
                if (result)
                {
                    Interlocked.Increment(ref _operationCounter);
                }
                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }


        // Зберегти дані у файл (thread-safe)
        public async Task<bool> SaveAsync()
        {
            if (string.IsNullOrEmpty(FilePath))
                throw new InvalidOperationException("FilePath не встановлено");

            // Використовуємо SemaphoreSlim для операцій з файлами
            await _fileSemaphore.WaitAsync();
            try
            {
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Auto,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                };

                var items = _items.Values.ToList();
                string jsonString = await Task.Run(() =>
                    JsonConvert.SerializeObject(items, settings));

                string directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Використання StreamWriter для асинхронного запису
                using (var writer = new StreamWriter(FilePath, false, System.Text.Encoding.UTF8))
                {
                    await writer.WriteAsync(jsonString);
                }

                Console.WriteLine($"✓ Дані збережено: {FilePath} ({_items.Count} елементів)");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Помилка збереження: {ex.Message}");
                return false;
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }


        // Завантажити дані з файлу
        public async Task<bool> LoadAsync()
        {
            if (string.IsNullOrEmpty(FilePath) || !File.Exists(FilePath))
                return false;

            await _fileSemaphore.WaitAsync();
            try
            {
                // Використання StreamReader для асинхронного читання
                string jsonString;
                using (var reader = new StreamReader(FilePath, System.Text.Encoding.UTF8))
                {
                    jsonString = await reader.ReadToEndAsync();
                }

                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                };

                var items = await Task.Run(() =>
                    JsonConvert.DeserializeObject<List<T>>(jsonString, settings));

                if (items != null)
                {
                    _items.Clear();
                    foreach (var item in items)
                    {
                        _items.TryAdd(item.Id, item);
                    }
                    Console.WriteLine($"✓ Дані завантажено: {FilePath} ({_items.Count} елементів)");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Помилка завантаження: {ex.Message}");
                return false;
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        // Кількість елементів
        public int Count() => _items.Count;


        // Кількість операцій
        public int GetOperationCount() => _operationCounter;

        // Реалізація IEnumerable<T>
        public IEnumerator<T> GetEnumerator()
        {
            return _items.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Dispose для звільнення ресурсів
        public void Dispose()
        {
            _semaphore?.Dispose();
            _fileSemaphore?.Dispose();
            _autoResetEvent?.Dispose();
        }
    }
}