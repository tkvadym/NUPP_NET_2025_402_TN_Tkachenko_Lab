using System;

namespace Restaurant.Common
{
    public class Beverage : MenuItem
    {
        public int Volume { get; set; }
        public bool IsAlcoholic { get; set; }
        public string Temperature { get; set; }

        public Beverage() : base() { }

        public Beverage(string name, decimal price, string description, int volume, bool isAlcoholic, string temperature)
            : base(name, price, description)
        {
            Volume = volume;
            IsAlcoholic = isAlcoholic;
            Temperature = temperature;
        }

        public void Serve()
        {
            Console.WriteLine($"Подаємо напій: {Name} ({Temperature})");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Volume}мл | {Temperature} | " +
                   (IsAlcoholic ? "Алкогольний" : "Безалкогольний");
        }

        public override string GetCategory()
        {
            return "Напій";
        }

        // ============ НОВИЙ МЕТОД ============
        // Створює новий напій із згенерованими випадковими даними
        public static Beverage CreateNew()
        {
            var random = new Random(Guid.NewGuid().GetHashCode());

            string[] names = { "Еспресо", "Капучино", "Латте", "Чай", "Сік", "Смузі",
                             "Лимонад", "Вода", "Какао", "Мохіто", "Вино", "Пиво" };

            string[] temperatures = { "Холодний", "Гарячий", "Кімнатної температури" };

            string[] descriptions = { "Освіжаючий напій", "Натуральний", "Преміум якість",
                                    "Фірмовий рецепт", "Сезонна пропозиція" };

            var name = $"{names[random.Next(names.Length)]} #{random.Next(1000, 9999)}";
            var price = (decimal)(random.Next(50, 300));
            var description = descriptions[random.Next(descriptions.Length)];
            var volume = random.Next(1, 4) * 100; // 100, 200, 300
            var isAlcoholic = random.Next(0, 5) == 0; // 20% шанс
            var temperature = temperatures[random.Next(temperatures.Length)];

            return new Beverage(name, price, description, volume, isAlcoholic, temperature);
        }
    }
}