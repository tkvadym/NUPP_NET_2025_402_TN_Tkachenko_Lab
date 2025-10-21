using System;

namespace Restaurant.Common
{
    // Базовий клас для всіх елементів меню
    public abstract class MenuItem
    {
        // Властивості
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        // Статичне поле - лічильник створених елементів
        private static int _totalItemsCreated = 0;

        // Статичний конструктор
        static MenuItem()
        {
            Console.WriteLine("Ініціалізація класу MenuItem");
        }

        // Конструктор за замовчуванням
        protected MenuItem()
        {
            Id = Guid.NewGuid();
            _totalItemsCreated++;
        }

        // Конструктор з параметрами
        protected MenuItem(string name, decimal price, string description) : this()
        {
            Name = name;
            Price = price;
            Description = description;
        }

        // Метод
        public virtual string GetInfo()
        {
            return $"{Name} - {Price} ₴ ({Description})";
        }

        // Статичний метод
        public static int GetTotalItemsCreated()
        {
            return _totalItemsCreated;
        }

        // Абстрактний метод
        public abstract string GetCategory();
    }
}