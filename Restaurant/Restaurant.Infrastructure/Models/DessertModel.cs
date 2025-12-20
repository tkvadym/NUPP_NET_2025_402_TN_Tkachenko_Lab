using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Infrastructure.Models
{
    [Table("Desserts")]
    public class DessertModel
    {
        [Key]
        public Guid Id { get; set; }

        // Связь один-к-одному с MenuItemModel
        [Required]
        public Guid MenuItemId { get; set; }

        [ForeignKey("MenuItemId")]
        public virtual MenuItemModel MenuItem { get; set; }

        public int SugarContent { get; set; }

        [MaxLength(100)]
        public string Type { get; set; }

        public bool IsGlutenFree { get; set; }
    }
}