using AutoMapper;
using Microsoft.Extensions.Logging;
using OMSApp.API.BLL.Dtos;
using OMSApp.API.BLL.Services.Interfaces;
using OMSApp.API.DAL.Entities;
using OMSApp.API.DAL.Repositories.Interfaces;

namespace OMSApp.API.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            IGenericRepository<Product> productRepository,
            IMapper mapper,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<OrderListItemDto>> GetOrdersForUserAsync(string userId)
        {
            // Repository səviyyəsində artıq userId-yə görə filtrlənir —
            // başqa istifadəçinin sifarişi bura heç vaxt gəlmir.
            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

            var result = new List<OrderListItemDto>();
            foreach (var o in orders)
            {
                // Cəm/sayğac üçün item-lər lazımdır — detallı sorğu ilə alaq
                var detailed = await _orderRepository.GetOrderWithDetailsAsync(o.Id);

                var dto = _mapper.Map<OrderListItemDto>(o);
                dto.ItemCount = detailed?.OrderItems.Count ?? 0;
                dto.TotalAmount = detailed?.OrderItems.Sum(oi => oi.Price * oi.Quantity) ?? 0;
                result.Add(dto);
            }
            return result;
        }

        public async Task<OrderDetailDto?> GetOrderDetailAsync(int orderId, string userId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);

            // VACİB: sifariş tapılmasa VƏ YA başqasına aid olsa, eyni cür null qaytarırıq.
            // Bu sayədə "sifariş mövcuddur amma sənin deyil" və "sifariş yoxdur" arasında
            // fərq bilinmir.
            if (order == null || order.UserId != userId)
            {
                _logger.LogWarning("Order {OrderId} not found or access denied for user {UserId}", orderId, userId);
                return null;
            }

            var dto = _mapper.Map<OrderDetailDto>(order);
            dto.TotalAmount = order.OrderItems.Sum(oi => oi.Price * oi.Quantity);
            dto.Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList();

            return dto;
        }

        public async Task<(bool Success, string? ErrorMessage, int OrderId)> CreateOrderAsync(string userId, CreateOrderDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                return (false, "Sifarişdə ən azı bir məhsul olmalıdır.", 0);
            }

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            // Əvvəlcə bütün məhsulları və stok yetərliliyini yoxlayırıq,
            // yalnız hamısı keçərlidirsə dəyişiklikləri tətbiq edirik.
            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0)
                {
                    return (false, "Miqdar müsbət ədəd olmalıdır.", 0);
                }

                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    return (false, $"Məhsul tapılmadı (Id: {item.ProductId}).", 0);
                }

                if (product.StockQuantity < item.Quantity)
                {
                    return (false, $"\"{product.Name}\" üçün kifayət qədər stok yoxdur. Mövcud: {product.StockQuantity}.", 0);
                }

                product.StockQuantity -= item.Quantity;
                await _productRepository.UpdateAsync(product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price // sifariş anındakı qiymət saxlanılır
                });
            }

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} created for user {UserId}", order.Id, userId);

            return (true, null, order.Id);
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteOrderAsync(int orderId, string userId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);

            // Ownership yoxlaması: sifariş yoxdursa VƏ YA başqasına aiddirsə, eyni cavab.
            if (order == null || order.UserId != userId)
            {
                _logger.LogWarning("Delete denied: order {OrderId} not found or not owned by {UserId}", orderId, userId);
                return (false, "Sifariş tapılmadı.");
            }

            // Stoku geri qaytarırıq
            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    await _productRepository.UpdateAsync(product);
                }
            }

            await _orderRepository.DeleteAsync(order);
            await _orderRepository.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} deleted by user {UserId}", orderId, userId);

            return (true, null);
        }
    }
}
