using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Infrastructure.Models
{
    [Table("Beverages")]
    public class BeverageModel
    {
        [Key]
        public Guid Id { get; set; }

        // Связь один-к-одному с MenuItemModel
        [Required]
        public Guid MenuItemId { get; set; }

        [ForeignKey("MenuItemId")]
        public virtual MenuItemModel MenuItem { get; set; }

        public int Volume { get; set; }

        public bool IsAlcoholic { get; set; }

        [MaxLength(50)]
        public string Temperature { get; set; }
    }
}