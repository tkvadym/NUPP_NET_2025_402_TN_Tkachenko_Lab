using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Restaurant.Common;
using Restaurant.Infrastructure;
using Restaurant.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Restaurant.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║   ЛАБОРАТОРНА РОБОТА №3 - ENTITY FRAMEWORK             ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // Налаштування підключення до БД
            var optionsBuilder = new DbContextOptionsBuilder<RestaurantContext>();
            string dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Restaurant.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");

            using (var context = new RestaurantContext(optionsBuilder.Options))
            {
                // Переконаємось, що база даних створена
                await context.Database.EnsureCreatedAsync();

                // Створюємо репозиторії
                var menuItemRepository = new Repository<MenuItemModel>(context);
                var dishRepository = new Repository<DishModel>(context);
                var beverageRepository = new Repository<BeverageModel>(context);
                var dessertRepository = new Repository<DessertModel>(context);
                var orderRepository = new Repository<OrderModel>(context);
                var orderItemRepository = new Repository<OrderItemModel>(context);

                // Примітка: OrderModel та OrderItemModel використовують int як ключ,
                // тому для них використовується GetByIdAsync(int id)

                // Створюємо CRUD сервіси
                var menuItemService = new CrudServiceAsyncModel<MenuItemModel>(menuItemRepository, context);
                var dishService = new CrudServiceAsyncModel<DishModel>(dishRepository, context);
                var beverageService = new CrudServiceAsyncModel<BeverageModel>(beverageRepository, context);
                var dessertService = new CrudServiceAsyncModel<DessertModel>(dessertRepository, context);

                System.Console.WriteLine("📊 Демонстрація роботи з базою даних:\n");

                // Перевірка, чи є дані в БД
                var existingData = await menuItemService.ReadAllAsync();
                if (existingData.Any())
                {
                    System.Console.WriteLine("⚠️  У базі даних вже є дані. Пропускаємо створення тестових даних.\n");
                }
                else
                {
                    // Створення тестових даних
                    System.Console.WriteLine("1️⃣ Створення тестових даних...");
                    await CreateTestData(context, menuItemService, dishService, beverageService, dessertService);
                }

                // Читання даних
                System.Console.WriteLine("\n2️⃣ Читання даних з БД...");
                await ReadDataFromDb(menuItemService, dishService, beverageService, dessertService);

                // Оновлення даних
                System.Console.WriteLine("\n3️⃣ Оновлення даних...");
                await UpdateData(context, dishService);

                // Демонстрація видалення (видаляємо тільки один тестовий елемент для демонстрації)
                System.Console.WriteLine("\n4️⃣ Демонстрація видалення даних...");
                await DemonstrateDelete(context, dessertService);

                // Демонстрація зв'язків
                System.Console.WriteLine("\n5️⃣ Демонстрація зв'язків один-до-одного та один-до-багатьох...");
                await DemonstrateRelationships(context);

                // Фінальна статистика
                System.Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
                System.Console.WriteLine("║                 ФІНАЛЬНА СТАТИСТИКА                    ║");
                System.Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

                var allMenuItems = await menuItemService.ReadAllAsync();
                var allDishes = await dishService.ReadAllAsync();
                var allBeverages = await beverageService.ReadAllAsync();
                var allDesserts = await dessertService.ReadAllAsync();
                var allOrders = await orderRepository.GetAllAsync();

                System.Console.WriteLine($"📋 Елементів меню: {allMenuItems.Count()}");
                System.Console.WriteLine($"🍽️  Страв: {allDishes.Count()}");
                System.Console.WriteLine($"🥤 Напоїв: {allBeverages.Count()}");
                System.Console.WriteLine($"🍰 Десертів: {allDesserts.Count()}");
                System.Console.WriteLine($"📦 Замовлень: {allOrders.Count()}");
                System.Console.WriteLine($"💾 База даних: {dbPath}");

                System.Console.WriteLine("\n✅ Лабораторну роботу виконано успішно!");
            }

            System.Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            System.Console.ReadKey();
        }

        static async Task CreateTestData(
            RestaurantContext context,
            CrudServiceAsyncModel<MenuItemModel> menuItemService,
            CrudServiceAsyncModel<DishModel> dishService,
            CrudServiceAsyncModel<BeverageModel> beverageService,
            CrudServiceAsyncModel<DessertModel> dessertService)
        {
            // Створюємо страви (більше даних для демонстрації)
            var dishNames = new[] { "Борщ український", "Котлета по-київськи", "Вареники з картоплею", "Голубці", "Шашлик", "Салат Цезар", "Піца Маргарита" };
            for (int i = 0; i < dishNames.Length; i++)
            {
                var menuItem = new MenuItemModel
                {
                    Id = Guid.NewGuid(),
                    Name = dishNames[i],
                    Price = 120 + i * 25,
                    Description = $"Смачна {dishNames[i].ToLower()} з найкращих інгредієнтів",
                    Discriminator = "Dish"
                };
                await menuItemService.CreateAsync(menuItem);

                var dish = new DishModel
                {
                    Id = Guid.NewGuid(),
                    MenuItemId = menuItem.Id,
                    MenuItem = menuItem,
                    Calories = 250 + i * 80,
                    CuisineType = i < 4 ? "Українська" : (i < 6 ? "Європейська" : "Італійська"),
                    IsVegetarian = i == 2 || i == 5 || i == 6
                };
                await dishService.CreateAsync(dish);
            }

            // Створюємо напої
            var beverageNames = new[] { "Кока-кола", "Апельсиновий сік", "Кава еспресо", "Чай зелений", "Морс вишневий" };
            for (int i = 0; i < beverageNames.Length; i++)
            {
                var menuItem = new MenuItemModel
                {
                    Id = Guid.NewGuid(),
                    Name = beverageNames[i],
                    Price = 30 + i * 10,
                    Description = $"Освіжаючий {beverageNames[i].ToLower()}",
                    Discriminator = "Beverage"
                };
                await menuItemService.CreateAsync(menuItem);

                var beverage = new BeverageModel
                {
                    Id = Guid.NewGuid(),
                    MenuItemId = menuItem.Id,
                    MenuItem = menuItem,
                    Volume = 200 + i * 50,
                    IsAlcoholic = false,
                    Temperature = i < 2 ? "Холодний" : "Гарячий"
                };
                await beverageService.CreateAsync(beverage);
            }

            // Створюємо десерти
            var dessertNames = new[] { "Тірамісу", "Чизкейк", "Наполеон", "Медовик", "Шоколадний торт" };
            for (int i = 0; i < dessertNames.Length; i++)
            {
                var menuItem = new MenuItemModel
                {
                    Id = Guid.NewGuid(),
                    Name = dessertNames[i],
                    Price = 90 + i * 15,
                    Description = $"Ніжний {dessertNames[i].ToLower()} для справжніх гурманів",
                    Discriminator = "Dessert"
                };
                await menuItemService.CreateAsync(menuItem);

                var dessert = new DessertModel
                {
                    Id = Guid.NewGuid(),
                    MenuItemId = menuItem.Id,
                    MenuItem = menuItem,
                    SugarContent = 25 + i * 8,
                    Type = i < 2 ? "Торт" : (i < 4 ? "Тістечко" : "Торт"),
                    IsGlutenFree = i == 1
                };
                await dessertService.CreateAsync(dessert);
            }

            System.Console.WriteLine("   ✓ Тестові дані створено");
        }

        static async Task ReadDataFromDb(
            CrudServiceAsyncModel<MenuItemModel> menuItemService,
            CrudServiceAsyncModel<DishModel> dishService,
            CrudServiceAsyncModel<BeverageModel> beverageService,
            CrudServiceAsyncModel<DessertModel> dessertService)
        {
            var menuItems = await menuItemService.ReadAllAsync();
            var dishes = await dishService.ReadAllAsync();
            var beverages = await beverageService.ReadAllAsync();
            var desserts = await dessertService.ReadAllAsync();

            System.Console.WriteLine($"   📋 Елементів меню: {menuItems.Count()}");
            System.Console.WriteLine($"   🍽️  Страв: {dishes.Count()}");
            System.Console.WriteLine($"   🥤 Напоїв: {beverages.Count()}");
            System.Console.WriteLine($"   🍰 Десертів: {desserts.Count()}");

            // Демонстрація пагінації
            var page1 = await menuItemService.ReadAllAsync(0, 3);
            System.Console.WriteLine($"   📄 Перша сторінка (3 елементи):");
            foreach (var item in page1)
            {
                System.Console.WriteLine($"      • {item.Name} - {item.Price} ₴");
            }
        }

        static async Task UpdateData(RestaurantContext context, CrudServiceAsyncModel<DishModel> dishService)
        {
            var dishes = await dishService.ReadAllAsync();
            var firstDish = dishes.FirstOrDefault();
            if (firstDish != null)
            {
                firstDish.Calories = 999;
                await dishService.UpdateAsync(firstDish);
                System.Console.WriteLine($"   ✓ Оновлено калорії страви '{firstDish.MenuItem?.Name}' до {firstDish.Calories}");
            }
        }

        static async Task DemonstrateDelete(RestaurantContext context, CrudServiceAsyncModel<DessertModel> dessertService)
        {
            var desserts = await dessertService.ReadAllAsync();
            // Видаляємо тільки один елемент для демонстрації, залишаємо решту в БД
            var dessertToDelete = desserts.Skip(1).FirstOrDefault();
            if (dessertToDelete != null)
            {
                await dessertService.RemoveAsync(dessertToDelete);
                System.Console.WriteLine($"   ✓ Демонстрація видалення: видалено десерт '{dessertToDelete.MenuItem?.Name}'");
                System.Console.WriteLine($"   ℹ️  Решта даних залишилася в базі для скріншотів");
            }
            else
            {
                System.Console.WriteLine("   ℹ️  Немає даних для демонстрації видалення");
            }
        }

        static async Task DemonstrateRelationships(RestaurantContext context)
        {
            // Демонстрація зв'язку один-до-одного (Dish -> MenuItem)
            var dishes = await context.Dishes
                .Include(d => d.MenuItem)
                .ToListAsync();

            System.Console.WriteLine("   🔗 Зв'язок один-до-одного (Dish -> MenuItem):");
            foreach (var dish in dishes.Take(3))
            {
                System.Console.WriteLine($"      • {dish.MenuItem?.Name} (Калорії: {dish.Calories})");
            }

            // Створюємо замовлення для демонстрації один-до-багатьох
            var menuItems = await context.MenuItems.Take(3).ToListAsync();
            if (menuItems.Any())
            {
                var order = new OrderModel
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = 0,
                    CustomerName = "Тестовий клієнт",
                    OrderItems = new List<OrderItemModel>()
                };

                foreach (var menuItem in menuItems)
                {
                    order.OrderItems.Add(new OrderItemModel
                    {
                        MenuItemId = menuItem.Id,
                        MenuItem = menuItem,
                        Quantity = 2,
                        Price = menuItem.Price
                    });
                    order.TotalAmount += menuItem.Price * 2;
                }

                context.Orders.Add(order);
                await context.SaveChangesAsync();

                // Демонстрація зв'язку один-до-багатьох (Order -> OrderItems)
                var orders = await context.Orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.MenuItem)
                    .ToListAsync();

                System.Console.WriteLine("\n   🔗 Зв'язок один-до-багатьох (Order -> OrderItems):");
                foreach (var ord in orders)
                {
                    System.Console.WriteLine($"      📦 Замовлення #{ord.Id} від {ord.CustomerName}");
                    System.Console.WriteLine($"         Сума: {ord.TotalAmount} ₴");
                    System.Console.WriteLine($"         Елементів: {ord.OrderItems.Count}");
                    foreach (var item in ord.OrderItems)
                    {
                        System.Console.WriteLine($"            • {item.MenuItem?.Name} x{item.Quantity} = {item.Price * item.Quantity} ₴");
                    }
                }
            }
        }
    }
}