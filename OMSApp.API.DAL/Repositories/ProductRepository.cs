using OMSApp.API.DAL.Data;
using OMSApp.API.DAL.Entities;
using OMSApp.API.DAL.Repositories.Interfaces;

namespace OMSApp.API.DAL.Repositories
{
    // Əgər sizdə bu adda artıq fayl varsa (məs. ProductGenericRepository.cs),
    // ya onu silib bunu qoyun, ya da bunun məzmununu onun içinə köçürün —
    // amma EYNİ ADDA İKİ CLASS eyni namespace-də OLMAMALIDIR.
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
