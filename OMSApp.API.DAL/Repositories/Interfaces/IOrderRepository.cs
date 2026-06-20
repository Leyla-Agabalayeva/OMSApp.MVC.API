using OMSApp.API.DAL.Entities;

namespace OMSApp.API.DAL.Repositories.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        // Yalnız müəyyən istifadəçinin sifarişlərini gətirir
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);

        // Tək sifarişi, item+product detallarıyla gətirir (ownership yoxlaması service qatında olacaq)
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
    }
}
