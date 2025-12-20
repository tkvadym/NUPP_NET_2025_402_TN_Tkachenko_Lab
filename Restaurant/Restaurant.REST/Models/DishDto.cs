using System;

namespace Restaurant.REST.Models
{
    /// <summary>
    /// Модель для передачі даних про страву через REST API
    /// </summary>
    public class DishDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Calories { get; set; }
        public string CuisineType { get; set; }
        public bool IsVegetarian { get; set; }
    }

    /// <summary>
    /// Модель для створення нової страви (без Id)
    /// </summary>
    public class CreateDishDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Calories { get; set; }
        public string CuisineType { get; set; }
        public bool IsVegetarian { get; set; }
    }

    /// <summary>
    /// Модель для оновлення страви (всі поля опціональні)
    /// </summary>
    public class UpdateDishDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int? Calories { get; set; }
        public string? CuisineType { get; set; }
        public bool? IsVegetarian { get; set; }
    }
}