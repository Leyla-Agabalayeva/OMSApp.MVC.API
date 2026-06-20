using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMSApp.API.DAL.Entities
{
    public class OrderItem:BaseEntity
    {

        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        // Sifariş anındakı qiymət (məhsulun qiyməti sonra dəyişsə belə tarixi qoruyur)
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }

}
