using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OMSApp.API.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        // Navigation property — OrderItem-lər bunu istifadə edir.
        // Əgər sizin Product.cs-də bu property artıq varsa, bu faylı kopyalamayın.
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
