using System;

namespace Restaurant.REST.Models
{
    /// <summary>
    /// Модель для передачі даних про напій через REST API
    /// </summary>
    public class BeverageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Volume { get; set; }
        public bool IsAlcoholic { get; set; }
        public string Temperature { get; set; }
    }

    /// <summary>
    /// Модель для створення нового напою (без Id)
    /// </summary>
    public class CreateBeverageDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Volume { get; set; }
        public bool IsAlcoholic { get; set; }
        public string Temperature { get; set; }
    }

    /// <summary>
    /// Модель для оновлення напою (всі поля опціональні)
    /// </summary>
    public class UpdateBeverageDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int? Volume { get; set; }
        public bool? IsAlcoholic { get; set; }
        public string? Temperature { get; set; }
    }
}