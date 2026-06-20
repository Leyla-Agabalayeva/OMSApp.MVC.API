using OMSApp.API.DAL.Entities;

using OMSApp.API.DAL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OMSApp.API.DAL.Repositories.Interfaces
{
    // Boş marker interfeys — bütün CRUD metodları IGenericRepository<Product>-dən gəlir.
    public interface IProductRepository : IGenericRepository<Product>
    {
    }
}
