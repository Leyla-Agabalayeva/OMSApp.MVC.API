using OMSApp.API.BLL.Dtos;

namespace OMSApp.API.BLL.Services.Interfaces
{
    public interface IOrderService
    {
        // Yalnız bu userId-yə aid sifarişləri qaytarır
        Task<IEnumerable<OrderListItemDto>> GetOrdersForUserAsync(string userId);

        // Sifarişi detallı qaytarır, AMMA yalnız sifarişin sahibi userId-yə uyğundursa.
        // Uyğun deyilsə null qaytarır (controller bunu 404 kimi emal edəcək).
        Task<OrderDetailDto?> GetOrderDetailAsync(int orderId, string userId);

        Task<(bool Success, string? ErrorMessage, int OrderId)> CreateOrderAsync(string userId, CreateOrderDto dto);

        // Yalnız sifarişin sahibi userId-yə uyğundursa silir, stoku geri qaytarır
        Task<(bool Success, string? ErrorMessage)> DeleteOrderAsync(int orderId, string userId);
    }
}
