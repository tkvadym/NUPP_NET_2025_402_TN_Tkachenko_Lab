using System;
using System.IO;
using Restaurant.Common;

namespace Restaurant.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.WriteLine("=== Система управління рестораном ===\n");

            // Шлях для збереження файлів
            string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string dishesFile = Path.Combine(dataFolder, "dishes.json");
            string beveragesFile = Path.Combine(dataFolder, "beverages.json");
            string dessertsFile = Path.Combine(dataFolder, "desserts.json");

            // ==================== СТРАВИ ====================
            System.Console.WriteLine("╔════════════════════════════════════════╗");
            System.Console.WriteLine("║         РОБОТА ЗІ СТРАВАМИ             ║");
            System.Console.WriteLine("╚════════════════════════════════════════╝\n");

            var dishService = new CrudService<Dish>();

            // Створення страв
            var dish1 = new Dish("Борщ", 250m, "Традиційний український суп", 350, "Українська", false);
            var dish2 = new Dish("Цезар", 320m, "Салат з куркою та сиром пармезан", 280, "Італійська", false);
            var dish3 = new Dish("Овочеве рагу", 180m, "Тушковані овочі з травами", 200, "Європейська", true);

            // Підписка на подію
            dish1.OnDishPrepared += (name) => System.Console.WriteLine($"  ✓ Страва '{name}' готова до подачі!");

            dishService.Create(dish1);
            dishService.Create(dish2);
            dishService.Create(dish3);

            System.Console.WriteLine($"\nВсього страв у базі: {dishService.Count()}\n");

            // Збереження страв у файл
            System.Console.WriteLine("--- Збереження страв у файл ---");
            dishService.Save(dishesFile);
            System.Console.WriteLine();

            // Читання всіх страв
            System.Console.WriteLine("--- Список всіх страв ---");
            foreach (var dish in dishService.ReadAll())
            {
                System.Console.WriteLine(dish.GetFullDescription());
                System.Console.WriteLine($"  Дорога страва: {(dish.IsExpensive(300m) ? "Так" : "Ні")}");
            }
            System.Console.WriteLine();

            // Приготування страви
            System.Console.WriteLine("--- Приготування страви ---");
            dish1.Prepare();
            System.Console.WriteLine();

            // Оновлення страви
            System.Console.WriteLine("--- Оновлення страви ---");
            dish2.Price = 350m;
            dishService.Update(dish2);
            System.Console.WriteLine();

            // Видалення страви
            System.Console.WriteLine("--- Видалення страви ---");
            dishService.Remove(dish3);
            System.Console.WriteLine($"Залишилось страв: {dishService.Count()}\n");

            // ==================== НАПОЇ ====================
            System.Console.WriteLine("╔════════════════════════════════════════╗");
            System.Console.WriteLine("║        РОБОТА З НАПОЯМИ                ║");
            System.Console.WriteLine("╚════════════════════════════════════════╝\n");

            var beverageService = new CrudService<Beverage>();

            var bev1 = new Beverage("Еспресо", 80m, "Міцна італійська кава", 30, false, "Гарячий");
            var bev2 = new Beverage("Апельсиновий сік", 120m, "Свіжовичавлений сік", 250, false, "Холодний");
            var bev3 = new Beverage("Латте", 110m, "Кава з молоком", 200, false, "Гарячий");

            beverageService.Create(bev1);
            beverageService.Create(bev2);
            beverageService.Create(bev3);

            System.Console.WriteLine($"\nВсього напоїв у базі: {beverageService.Count()}\n");

            // Збереження напоїв у файл
            System.Console.WriteLine("--- Збереження напоїв у файл ---");
            beverageService.Save(beveragesFile);
            System.Console.WriteLine();

            System.Console.WriteLine("--- Список напоїв ---");
            foreach (var beverage in beverageService.ReadAll())
            {
                System.Console.WriteLine(beverage.GetFullDescription());
                beverage.Serve();
            }
            System.Console.WriteLine();

            // ==================== ДЕСЕРТИ ====================
            System.Console.WriteLine("╔════════════════════════════════════════╗");
            System.Console.WriteLine("║         РОБОТА З ДЕСЕРТАМИ             ║");
            System.Console.WriteLine("╚════════════════════════════════════════╝\n");

            var dessertService = new CrudService<Dessert>();

            var dessert1 = new Dessert("Тірамісу", 280m, "Італійський десерт з маскарпоне", 45, "Торт", false);
            var dessert2 = new Dessert("Чізкейк", 320m, "Ніжний сирний торт", 50, "Торт", true);

            dessertService.Create(dessert1);
            dessertService.Create(dessert2);

            System.Console.WriteLine($"\nВсього десертів у базі: {dessertService.Count()}\n");

            // Збереження десертів у файл
            System.Console.WriteLine("--- Збереження десертів у файл ---");
            dessertService.Save(dessertsFile);
            System.Console.WriteLine();

            System.Console.WriteLine("--- Список десертів ---");
            foreach (var dessert in dessertService.ReadAll())
            {
                System.Console.WriteLine(dessert.GetFullDescription());
                dessert.Decorate();
            }
            System.Console.WriteLine();

            // ==================== ЗАВАНТАЖЕННЯ З ФАЙЛІВ ====================
            System.Console.WriteLine("╔════════════════════════════════════════╗");
            System.Console.WriteLine("║      ДЕМОНСТРАЦІЯ ЗАВАНТАЖЕННЯ ДАНИХ   ║");
            System.Console.WriteLine("╚════════════════════════════════════════╝\n");

            // Створюємо нові порожні сервіси
            System.Console.WriteLine("--- Створення нових порожніх сервісів ---");
            var newDishService = new CrudService<Dish>();
            var newBeverageService = new CrudService<Beverage>();
            var newDessertService = new CrudService<Dessert>();

            System.Console.WriteLine($"Страв у новому сервісі: {newDishService.Count()}");
            System.Console.WriteLine($"Напоїв у новому сервісі: {newBeverageService.Count()}");
            System.Console.WriteLine($"Десертів у новому сервісі: {newDessertService.Count()}\n");

            // Завантажуємо дані з файлів
            System.Console.WriteLine("--- Завантаження даних з файлів ---");
            newDishService.Load(dishesFile);
            newBeverageService.Load(beveragesFile);
            newDessertService.Load(dessertsFile);
            System.Console.WriteLine();

            System.Console.WriteLine("--- Перевірка завантажених даних ---");
            System.Console.WriteLine($"Страв завантажено: {newDishService.Count()}");
            System.Console.WriteLine($"Напоїв завантажено: {newBeverageService.Count()}");
            System.Console.WriteLine($"Десертів завантажено: {newDessertService.Count()}\n");

            // Виведення завантажених страв
            System.Console.WriteLine("--- Завантажені страви ---");
            foreach (var dish in newDishService.ReadAll())
            {
                System.Console.WriteLine($"  • {dish.Name} - {dish.Price} ₴");
            }
            System.Console.WriteLine();

            // ==================== СТАТИСТИКА ====================
            System.Console.WriteLine("╔════════════════════════════════════════╗");
            System.Console.WriteLine("║            СТАТИСТИКА                  ║");
            System.Console.WriteLine("╚════════════════════════════════════════╝\n");
            System.Console.WriteLine($"Всього створено елементів меню: {MenuItem.GetTotalItemsCreated()}");
            System.Console.WriteLine($"\nФайли збережені у папці: {dataFolder}");
            System.Console.WriteLine($"  • {Path.GetFileName(dishesFile)}");
            System.Console.WriteLine($"  • {Path.GetFileName(beveragesFile)}");
            System.Console.WriteLine($"  • {Path.GetFileName(dessertsFile)}");

            System.Console.WriteLine("\n\nНатисніть будь-яку клавішу для виходу...");
            System.Console.ReadKey();
        }
    }
}