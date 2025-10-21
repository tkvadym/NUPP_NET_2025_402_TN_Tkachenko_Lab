using System;

namespace Restaurant.Common
{
    // Клас наслідується від MenuItem
    public class Dessert : MenuItem
    {
        public int SugarContent { get; set; } // в грамах
        public string Type { get; set; } // Торт, Морозиво, Пиріжок тощо
        public bool IsGlutenFree { get; set; }

        // Конструктор за замовчуванням
        public Dessert() : base()
        {
        }

        // Конструктор з параметрами
        public Dessert(string name, decimal price, string description, int sugarContent, string type, bool isGlutenFree)
            : base(name, price, description)
        {
            SugarContent = sugarContent;
            Type = type;
            IsGlutenFree = isGlutenFree;
        }

        // Метод
        public void Decorate()
        {
            Console.WriteLine($"Прикрашаємо десерт: {Name}");
        }

        // Перевизначення методу
        public override string GetInfo()
        {
            return base.GetInfo() + $" | {Type} | Цукор: {SugarContent}г | " +
                   (IsGlutenFree ? "Без глютену" : "Містить глютен");
        }

        // Реалізація абстрактного методу
        public override string GetCategory()
        {
            return "Десерт";
        }
    }
}