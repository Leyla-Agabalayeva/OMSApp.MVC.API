using OMSApp.API.DAL.Entities;

namespace OMSApp.API.BLL.Dtos
{
    // Sifariş siyahısı üçün yığcam görünüş
    public class OrderListItemDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }

        // AutoMapper bunları avtomatik map edə bilmir (hesablanmış sahələrdir),
        // service qatında manual təyin olunacaq.
        public decimal TotalAmount { get; set; }
        public int ItemCount { get; set; }
    }

    // Tək sifarişin tam detalları (item-lər daxil)
    public class OrderDetailDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal => Quantity * Price;
    }

    // Yeni sifariş yaratmaq üçün input
    public class CreateOrderDto
    {
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
