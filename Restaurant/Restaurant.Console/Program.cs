using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Restaurant.Common;

namespace Restaurant.Console
{
    class Program
    {
        // Примітиви синхронізації для демонстрації
        private static readonly object _lockObject = new object();
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(5, 5);
        private static readonly AutoResetEvent _autoResetEvent = new AutoResetEvent(false);
        private static int _sharedCounter = 0;

        static async Task Main(string[] args)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║   ЛАБОРАТОРНА РОБОТА №2 - АСИНХРОННІСТЬ ТА LINQ       ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string dishesFile = Path.Combine(dataFolder, "dishes_async.json");
            string beveragesFile = Path.Combine(dataFolder, "beverages_async.json");
            string dessertsFile = Path.Combine(dataFolder, "desserts_async.json");

            // ==================== ДЕМОНСТРАЦІЯ ПРИМІТИВІВ СИНХРОНІЗАЦІЇ ====================
            System.Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║        ДЕМОНСТРАЦІЯ ПРИМІТИВІВ СИНХРОНІЗАЦІЇ           ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            await DemonstrateSynchronizationPrimitives();

            // ==================== ПАРАЛЕЛЬНЕ СТВОРЕННЯ СТРАВ ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║     ПАРАЛЕЛЬНЕ СТВОРЕННЯ 1000+ СТРАВ                   ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            var dishService = new CrudServiceAsync<Dish>(dishesFile);
            await GenerateItemsParallel(dishService, Dish.CreateNew, 1500, "страв");
            await AnalyzeAndSaveData(dishService, "Страви");

            // ==================== ПАРАЛЕЛЬНЕ СТВОРЕННЯ НАПОЇВ ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║     ПАРАЛЕЛЬНЕ СТВОРЕННЯ 1000+ НАПОЇВ                  ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            var beverageService = new CrudServiceAsync<Beverage>(beveragesFile);
            await GenerateItemsParallel(beverageService, Beverage.CreateNew, 1200, "напоїв");
            await AnalyzeAndSaveData(beverageService, "Напої");

            // ==================== ПАРАЛЕЛЬНЕ СТВОРЕННЯ ДЕСЕРТІВ ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║     ПАРАЛЕЛЬНЕ СТВОРЕННЯ 1000+ ДЕСЕРТІВ                ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            var dessertService = new CrudServiceAsync<Dessert>(dessertsFile);
            await GenerateItemsParallel(dessertService, Dessert.CreateNew, 1000, "десертів");
            await AnalyzeAndSaveData(dessertService, "Десерти");

            // ==================== ДЕМОНСТРАЦІЯ LINQ ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║            ДЕМОНСТРАЦІЯ LINQ ЗАПИТІВ                   ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            await DemonstrateLinqQueries(dishService, beverageService, dessertService);

            // ==================== ПАГІНАЦІЯ ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║              ДЕМОНСТРАЦІЯ ПАГІНАЦІЇ                    ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            await DemonstratePagination(dishService);

            // ==================== ФІНАЛЬНА СТАТИСТИКА ====================
            System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║                 ФІНАЛЬНА СТАТИСТИКА                    ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            System.Console.WriteLine($"📊 Всього створено елементів меню: {MenuItem.GetTotalItemsCreated()}");
            System.Console.WriteLine($"📁 Файли збережено у: {dataFolder}");
            System.Console.WriteLine($"   • {Path.GetFileName(dishesFile)}");
            System.Console.WriteLine($"   • {Path.GetFileName(beveragesFile)}");
            System.Console.WriteLine($"   • {Path.GetFileName(dessertsFile)}");

            System.Console.WriteLine("\n✅ Лабораторну роботу виконано успішно!");
            System.Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            System.Console.ReadKey();
        }


        // Демонстрація примітивів синхронізації
        static async Task DemonstrateSynchronizationPrimitives()
        {
            System.Console.WriteLine("🔒 1. Демонстрація Lock:");
            await DemonstrateLock();

            System.Console.WriteLine("\n🚦 2. Демонстрація Semaphore:");
            await DemonstrateSemaphore();

            System.Console.WriteLine("\n🎯 3. Демонстрація AutoResetEvent:");
            await DemonstrateAutoResetEvent();

            System.Console.WriteLine("\n⚡ 4. Демонстрація Interlocked:");
            await Task.Run(() => DemonstrateInterlocked());
        }

        static async Task DemonstrateLock()
        {
            _sharedCounter = 0;
            var tasks = new List<Task>();

            for (int i = 0; i < 10; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    for (int j = 0; j < 100; j++)
                    {
                        lock (_lockObject)
                        {
                            _sharedCounter++;
                        }
                    }
                }));
            }

            await Task.WhenAll(tasks);
            System.Console.WriteLine($"   Лічильник з Lock: {_sharedCounter} (очікувалось 1000)");
        }

        static async Task DemonstrateSemaphore()
        {
            var tasks = new List<Task>();
            int completedTasks = 0;

            for (int i = 0; i < 10; i++)
            {
                int taskId = i;
                tasks.Add(Task.Run(async () =>
                {
                    await _semaphore.WaitAsync();
                    try
                    {
                        System.Console.WriteLine($"   Задача {taskId} увійшла в семафор");
                        await Task.Delay(100); // Імітація роботи
                        Interlocked.Increment(ref completedTasks);
                    }
                    finally
                    {
                        _semaphore.Release();
                        System.Console.WriteLine($"   Задача {taskId} вийшла з семафору");
                    }
                }));
            }

            await Task.WhenAll(tasks);
            System.Console.WriteLine($"   Всього задач виконано: {completedTasks}");
        }

        static async Task DemonstrateAutoResetEvent()
        {
            int processedItems = 0;

            var producer = Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(200);
                    System.Console.WriteLine($"   Виробник: елемент {i} готовий");
                    _autoResetEvent.Set(); // Сигнал споживачу
                }
            });

            var consumer = Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    _autoResetEvent.WaitOne(); // Очікування сигналу
                    processedItems++;
                    System.Console.WriteLine($"   Споживач: оброблено елемент {i}");
                }
            });

            await Task.WhenAll(producer, consumer);
            System.Console.WriteLine($"   Всього оброблено елементів: {processedItems}");
        }

        static void DemonstrateInterlocked()
        {
            int counter = 0;
            var tasks = new List<Task>();

            for (int i = 0; i < 100; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    for (int j = 0; j < 100; j++)
                    {
                        Interlocked.Increment(ref counter);
                    }
                }));
            }

            Task.WaitAll(tasks.ToArray());
            System.Console.WriteLine($"   Лічильник з Interlocked: {counter} (очікувалось 10000)");
        }


        // Паралельна генерація елементів
        static async Task GenerateItemsParallel<T>(CrudServiceAsync<T> service, Func<T> createFunc, int count, string itemType) where T : MenuItem
        {
            var stopwatch = Stopwatch.StartNew();
            System.Console.WriteLine($"⏱️  Генерація {count} {itemType}...");

            var tasks = new List<Task>();
            int createdCount = 0;

            // Використовуємо Parallel.For для паралельного створення
            await Task.Run(() =>
            {
                Parallel.For(0, count, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i =>
                {
                    var item = createFunc();
                    service.CreateAsync(item).Wait();
                    Interlocked.Increment(ref createdCount);

                    if ((i + 1) % 200 == 0)
                    {
                        System.Console.WriteLine($"   Створено: {i + 1}/{count}");
                    }
                });
            });

            stopwatch.Stop();
            System.Console.WriteLine($"✅ Створено {createdCount} {itemType} за {stopwatch.ElapsedMilliseconds} мс");
            System.Console.WriteLine($"   Середня швидкість: {count / stopwatch.Elapsed.TotalSeconds:F2} елементів/сек");
        }


        // Аналіз даних та збереження
        static async Task AnalyzeAndSaveData<T>(CrudServiceAsync<T> service, string category) where T : MenuItem
        {
            System.Console.WriteLine($"\n📊 Аналіз даних: {category}");

            var allItems = await service.ReadAllAsync();
            var prices = allItems.Select(item => item.Price).ToList();

            if (prices.Any())
            {
                var minPrice = prices.Min();
                var maxPrice = prices.Max();
                var avgPrice = prices.Average();

                System.Console.WriteLine($"   💰 Ціна мінімальна: {minPrice:F2} ₴");
                System.Console.WriteLine($"   💰 Ціна максимальна: {maxPrice:F2} ₴");
                System.Console.WriteLine($"   💰 Ціна середня: {avgPrice:F2} ₴");
            }

            // Аналіз специфічних властивостей
            if (typeof(T) == typeof(Dish))
            {
                var dishes = allItems.Cast<Dish>().ToList();
                var calories = dishes.Select(d => d.Calories).ToList();
                System.Console.WriteLine($"   🔥 Калорії мінімальні: {calories.Min()} ккал");
                System.Console.WriteLine($"   🔥 Калорії максимальні: {calories.Max()} ккал");
                System.Console.WriteLine($"   🔥 Калорії середні: {calories.Average():F2} ккал");
            }
            else if (typeof(T) == typeof(Beverage))
            {
                var beverages = allItems.Cast<Beverage>().ToList();
                var volumes = beverages.Select(b => b.Volume).ToList();
                System.Console.WriteLine($"   🥤 Об'єм мінімальний: {volumes.Min()} мл");
                System.Console.WriteLine($"   🥤 Об'єм максимальний: {volumes.Max()} мл");
                System.Console.WriteLine($"   🥤 Об'єм середній: {volumes.Average():F2} мл");
            }
            else if (typeof(T) == typeof(Dessert))
            {
                var desserts = allItems.Cast<Dessert>().ToList();
                var sugar = desserts.Select(d => d.SugarContent).ToList();
                System.Console.WriteLine($"   🍰 Цукор мінімальний: {sugar.Min()} г");
                System.Console.WriteLine($"   🍰 Цукор максимальний: {sugar.Max()} г");
                System.Console.WriteLine($"   🍰 Цукор середній: {sugar.Average():F2} г");
            }

            // Збереження у файл
            System.Console.WriteLine($"\n💾 Збереження даних...");
            await service.SaveAsync();
        }


        // Демонстрація LINQ запитів
        static async Task DemonstrateLinqQueries(CrudServiceAsync<Dish> dishService,
            CrudServiceAsync<Beverage> beverageService, CrudServiceAsync<Dessert> dessertService)
        {
            // LINQ для страв
            System.Console.WriteLine("🔍 LINQ запити для страв:");
            var dishes = await dishService.ReadAllAsync();

            var vegetarianDishes = dishes.Where(d => d.IsVegetarian).Take(5);
            System.Console.WriteLine($"   • Вегетаріанських страв: {vegetarianDishes.Count()}");

            var highCalorieDishes = dishes.Where(d => d.Calories > 600).OrderByDescending(d => d.Calories).Take(3);
            System.Console.WriteLine($"   • Висококалорійні страви (топ 3):");
            foreach (var dish in highCalorieDishes)
            {
                System.Console.WriteLine($"     - {dish.Name}: {dish.Calories} ккал");
            }

            var dishesByCuisine = dishes.GroupBy(d => d.CuisineType)
                .Select(g => new { Cuisine = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(3);
            System.Console.WriteLine($"   • Страви за типом кухні (топ 3):");
            foreach (var group in dishesByCuisine)
            {
                System.Console.WriteLine($"     - {group.Cuisine}: {group.Count} страв");
            }

            // LINQ для напоїв
            System.Console.WriteLine("\n🔍 LINQ запити для напоїв:");
            var beverages = await beverageService.ReadAllAsync();

            var alcoholicCount = beverages.Count(b => b.IsAlcoholic);
            System.Console.WriteLine($"   • Алкогольних напоїв: {alcoholicCount}");

            var avgVolume = beverages.Average(b => b.Volume);
            System.Console.WriteLine($"   • Середній об'єм: {avgVolume:F2} мл");

            var beveragesByTemp = beverages.GroupBy(b => b.Temperature)
                .Select(g => new { Temp = g.Key, Count = g.Count() });
            System.Console.WriteLine($"   • Напої за температурою:");
            foreach (var group in beveragesByTemp)
            {
                System.Console.WriteLine($"     - {group.Temp}: {group.Count}");
            }

            // LINQ для десертів
            System.Console.WriteLine("\n🔍 LINQ запити для десертів:");
            var desserts = await dessertService.ReadAllAsync();

            var glutenFreeCount = desserts.Count(d => d.IsGlutenFree);
            System.Console.WriteLine($"   • Десертів без глютену: {glutenFreeCount}");

            var lowSugarDesserts = desserts.Where(d => d.SugarContent < 40)
                .OrderBy(d => d.SugarContent)
                .Take(5);
            System.Console.WriteLine($"   • Десерти з низьким вмістом цукру (топ 5):");
            foreach (var dessert in lowSugarDesserts)
            {
                System.Console.WriteLine($"     - {dessert.Name}: {dessert.SugarContent}г цукру");
            }

            // Комбінований LINQ запит
            System.Console.WriteLine("\n🔍 Комбінований аналіз:");
            var totalItems = dishes.Count() + beverages.Count() + desserts.Count();
            var avgPriceAll = (dishes.Average(d => d.Price) +
                               beverages.Average(b => b.Price) +
                               desserts.Average(d => d.Price)) / 3;

            System.Console.WriteLine($"   • Всього елементів: {totalItems}");
            System.Console.WriteLine($"   • Середня ціна по всім категоріям: {avgPriceAll:F2} ₴");
        }


        // Демонстрація пагінації
        static async Task DemonstratePagination(CrudServiceAsync<Dish> service)
        {
            const int pageSize = 10;
            int totalItems = service.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            System.Console.WriteLine($"📄 Всього елементів: {totalItems}");
            System.Console.WriteLine($"📄 Розмір сторінки: {pageSize}");
            System.Console.WriteLine($"📄 Всього сторінок: {totalPages}\n");

            // Показуємо перші 3 сторінки
            for (int page = 0; page < Math.Min(3, totalPages); page++)
            {
                var items = await service.ReadAllAsync(page, pageSize);
                System.Console.WriteLine($"   Сторінка {page + 1}:");
                foreach (var item in items.Take(3)) // Показуємо тільки перші 3
                {
                    System.Console.WriteLine($"     • {item.Name} - {item.Price} ₴");
                }
                if (items.Count() > 3)
                {
                    System.Console.WriteLine($"     ... та ще {items.Count() - 3} елементів");
                }
            }

            if (totalPages > 3)
            {
                System.Console.WriteLine($"   ... та ще {totalPages - 3} сторінок");
            }
        }
    }
}