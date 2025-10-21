using System;

namespace Restaurant.Common
{
    // Клас наслідується від MenuItem
    public class Dish : MenuItem
    {
        public int Calories { get; set; }
        public string CuisineType { get; set; }
        public bool IsVegetarian { get; set; }

        // Делегат
        public delegate void DishPreparedHandler(string dishName);

        // Подія
        public event DishPreparedHandler OnDishPrepared;

        // Конструктор за замовчуванням
        public Dish() : base()
        {
        }

        // Конструктор з параметрами
        public Dish(string name, decimal price, string description, int calories, string cuisineType, bool isVegetarian)
            : base(name, price, description)
        {
            Calories = calories;
            CuisineType = cuisineType;
            IsVegetarian = isVegetarian;
        }

        // Метод
        public void Prepare()
        {
            Console.WriteLine($"Готуємо страву: {Name}");
            // Виклик події
            OnDishPrepared?.Invoke(Name);
        }

        // Перевизначення методу
        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Calories} ккал | {CuisineType} | " +
                   (IsVegetarian ? "Вегетаріанське" : "Невегетаріанське");
        }

        // Реалізація абстрактного методу
        public override string GetCategory()
        {
            return "Основна страва";
        }
    }
}