using System;

namespace Restaurant.Common
{
    // Клас наслідується від MenuItem
    public class Beverage : MenuItem
    {
        public int Volume { get; set; } // в мл
        public bool IsAlcoholic { get; set; }
        public string Temperature { get; set; } // Холодний/Гарячий

        // Конструктор за замовчуванням
        public Beverage() : base()
        {
        }

        // Конструктор з параметрами
        public Beverage(string name, decimal price, string description, int volume, bool isAlcoholic, string temperature)
            : base(name, price, description)
        {
            Volume = volume;
            IsAlcoholic = isAlcoholic;
            Temperature = temperature;
        }

        // Метод
        public void Serve()
        {
            Console.WriteLine($"Подаємо напій: {Name} ({Temperature})");
        }

        // Перевизначення методу
        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Volume}мл | {Temperature} | " +
                   (IsAlcoholic ? "Алкогольний" : "Безалкогольний");
        }

        // Реалізація абстрактного методу
        public override string GetCategory()
        {
            return "Напій";
        }
    }
}