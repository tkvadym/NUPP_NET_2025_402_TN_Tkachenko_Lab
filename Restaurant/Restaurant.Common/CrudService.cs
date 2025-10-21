using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;

namespace Restaurant.Common
{
    // Дженерик CRUD сервіс
    public class CrudService<T> : ICrudService<T> where T : MenuItem
    {
        // Колекція для зберігання даних
        private List<T> _items;

        // Конструктор
        public CrudService()
        {
            _items = new List<T>();
        }

        // Метод створення
        public void Create(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            _items.Add(element);
            Console.WriteLine($"Елемент '{element.Name}' додано до бази");
        }

        // Метод читання за ID
        public T Read(Guid id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item == null)
                Console.WriteLine($"Елемент з ID {id} не знайдено");
            return item;
        }

        // Метод читання всіх елементів
        public IEnumerable<T> ReadAll()
        {
            return _items;
        }

        // Метод оновлення
        public void Update(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            var existingItem = Read(element.Id);
            if (existingItem != null)
            {
                var index = _items.IndexOf(existingItem);
                _items[index] = element;
                Console.WriteLine($"Елемент '{element.Name}' оновлено");
            }
            else
            {
                Console.WriteLine($"Елемент з ID {element.Id} не знайдено для оновлення");
            }
        }

        // Метод видалення
        public void Remove(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            var removed = _items.Remove(element);
            if (removed)
                Console.WriteLine($"Елемент '{element.Name}' видалено з бази");
            else
                Console.WriteLine($"Елемент '{element.Name}' не знайдено для видалення");
        }

        // Метод отримання кількості елементів
        public int Count()
        {
            return _items.Count;
        }

        // Метод збереження даних у файл
        public void Save(string filePath)
        {
            try
            {
                // Налаштування серіалізації JSON
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented, // Красиве форматування
                    TypeNameHandling = TypeNameHandling.Auto, // Збереження інформації про типи
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                };

                // Серіалізація в JSON
                string jsonString = JsonConvert.SerializeObject(_items, settings);

                // Створення директорії, якщо не існує
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Запис у файл
                File.WriteAllText(filePath, jsonString);

                Console.WriteLine($"✓ Дані успішно збережено у файл: {filePath}");
                Console.WriteLine($"  Кількість елементів: {_items.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Помилка при збереженні файлу: {ex.Message}");
                throw;
            }
        }

        // Метод завантаження даних з файлу
        public void Load(string filePath)
        {
            try
            {
                // Перевірка існування файлу
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"✗ Файл не знайдено: {filePath}");
                    return;
                }

                // Читання файлу
                string jsonString = File.ReadAllText(filePath);

                // Перевірка на порожній файл
                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    Console.WriteLine($"✗ Файл порожній: {filePath}");
                    return;
                }

                // Налаштування десеріалізації JSON
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                };

                // Десеріалізація з JSON
                var loadedItems = JsonConvert.DeserializeObject<List<T>>(jsonString, settings);

                if (loadedItems != null)
                {
                    _items = loadedItems;
                    Console.WriteLine($"✓ Дані успішно завантажено з файлу: {filePath}");
                    Console.WriteLine($"  Кількість елементів: {_items.Count}");
                }
                else
                {
                    Console.WriteLine($"✗ Не вдалося десеріалізувати дані з файлу");
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"✗ Помилка при читанні JSON: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Помилка при завантаженні файлу: {ex.Message}");
                throw;
            }
        }
    }
}