using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Infrastructure.Models
{
    [Table("Dishes")]
    public class DishModel
    {
        [Key]
        public Guid Id { get; set; }

        // Связь один-к-одному с MenuItemModel
        [Required]
        public Guid MenuItemId { get; set; }

        [ForeignKey("MenuItemId")]
        public virtual MenuItemModel MenuItem { get; set; }

        public int Calories { get; set; }

        [MaxLength(100)]
        public string CuisineType { get; set; }

        public bool IsVegetarian { get; set; }
    }
}