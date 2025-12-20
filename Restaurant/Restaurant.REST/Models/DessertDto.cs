using System;

namespace Restaurant.REST.Models
{
    /// <summary>
    /// Модель для передачі даних про десерт через REST API
    /// </summary>
    public class DessertDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int SugarContent { get; set; }
        public string Type { get; set; }
        public bool IsGlutenFree { get; set; }
    }

    /// <summary>
    /// Модель для створення нового десерту (без Id)
    /// </summary>
    public class CreateDessertDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int SugarContent { get; set; }
        public string Type { get; set; }
        public bool IsGlutenFree { get; set; }
    }

    /// <summary>
    /// Модель для оновлення десерту (всі поля опціональні)
    /// </summary>
    public class UpdateDessertDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int? SugarContent { get; set; }
        public string? Type { get; set; }
        public bool? IsGlutenFree { get; set; }
    }
}