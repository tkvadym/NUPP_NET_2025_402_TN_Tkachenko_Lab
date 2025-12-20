using System;

namespace Restaurant.Common
{
    public class Dish : MenuItem
    {
        public int Calories { get; set; }
        public string CuisineType { get; set; }
        public bool IsVegetarian { get; set; }

        public delegate void DishPreparedHandler(string dishName);
        public event DishPreparedHandler OnDishPrepared;

        public Dish() : base() { }

        public Dish(string name, decimal price, string description, int calories, string cuisineType, bool isVegetarian)
            : base(name, price, description)
        {
            Calories = calories;
            CuisineType = cuisineType;
            IsVegetarian = isVegetarian;
        }

        public void Prepare()
        {
            Console.WriteLine($"Готуємо страву: {Name}");
            OnDishPrepared?.Invoke(Name);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Calories} ккал | {CuisineType} | " +
                   (IsVegetarian ? "Вегетаріанське" : "Невегетаріанське");
        }

        public override string GetCategory()
        {
            return "Основна страва";
        }

        // ============ НОВИЙ МЕТОД ============
        // Створює нову страву із згенерованими випадковими даними

        public static Dish CreateNew()
        {
            var random = new Random(Guid.NewGuid().GetHashCode());

            string[] names = { "Борщ", "Цезар", "Рагу", "Стейк", "Паста", "Суші", "Паелья",
                             "Ризотто", "Карбонара", "Гуляш", "Біфстроганов", "Лазанья" };

            string[] cuisines = { "Українська", "Італійська", "Японська", "Французька",
                                "Іспанська", "Американська", "Грецька" };

            string[] descriptions = { "Смачна страва", "Традиційний рецепт", "Авторська страва",
                                    "Сезонна пропозиція", "Фірмова страва" };

            var name = $"{names[random.Next(names.Length)]} #{random.Next(1000, 9999)}";
            var price = (decimal)(random.Next(100, 800));
            var description = descriptions[random.Next(descriptions.Length)];
            var calories = random.Next(200, 1200);
            var cuisine = cuisines[random.Next(cuisines.Length)];
            var isVegetarian = random.Next(0, 2) == 0;

            return new Dish(name, price, description, calories, cuisine, isVegetarian);
        }
    }
}