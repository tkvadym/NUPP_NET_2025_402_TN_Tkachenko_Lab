using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Infrastructure.Models
{
    // Базовый класс для всех элементов меню в базе данных
    [Table("MenuItems")]
    public class MenuItemModel
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        // Дискриминатор для наследования (Table-per-Type)
        [Required]
        [MaxLength(50)]
        public string Discriminator { get; set; }
    }
}