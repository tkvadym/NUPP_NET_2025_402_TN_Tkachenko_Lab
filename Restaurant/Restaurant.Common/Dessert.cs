using System;

namespace Restaurant.Common
{
    public class Dessert : MenuItem
    {
        public int SugarContent { get; set; }
        public string Type { get; set; }
        public bool IsGlutenFree { get; set; }

        public Dessert() : base() { }

        public Dessert(string name, decimal price, string description, int sugarContent, string type, bool isGlutenFree)
            : base(name, price, description)
        {
            SugarContent = sugarContent;
            Type = type;
            IsGlutenFree = isGlutenFree;
        }

        public void Decorate()
        {
            Console.WriteLine($"Прикрашаємо десерт: {Name}");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Type} | Цукор: {SugarContent}г | " +
                   (IsGlutenFree ? "Без глютену" : "Містить глютен");
        }

        public override string GetCategory()
        {
            return "Десерт";
        }

        // ============ НОВИЙ МЕТОД ============
        // Створює новий десерт із згенерованими випадковими даними

        public static Dessert CreateNew()
        {
            var random = new Random(Guid.NewGuid().GetHashCode());

            string[] names = { "Тірамісу", "Чізкейк", "Брауні", "Панакота", "Макарон",
                             "Еклер", "Профітролі", "Штрудель", "Торт", "Кекс" };

            string[] types = { "Торт", "Тістечко", "Морозиво", "Желе", "Пудинг" };

            string[] descriptions = { "Ніжний смак", "Італійський десерт", "Шоколадний",
                                    "З фруктами", "Класичний рецепт" };

            var name = $"{names[random.Next(names.Length)]} #{random.Next(1000, 9999)}";
            var price = (decimal)(random.Next(150, 500));
            var description = descriptions[random.Next(descriptions.Length)];
            var sugar = random.Next(20, 80);
            var type = types[random.Next(types.Length)];
            var isGlutenFree = random.Next(0, 3) == 0; // 33% шанс

            return new Dessert(name, price, description, sugar, type, isGlutenFree);
        }
    }
}