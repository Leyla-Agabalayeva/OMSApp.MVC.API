using AutoMapper;
using Microsoft.Extensions.Logging;
using OMSApp.API.BLL.Dtos;
using OMSApp.API.BLL.Services.Interfaces;
using OMSApp.API.DAL.Entities;
using OMSApp.API.DAL.Repositories.Interfaces;

// DİQQƏT: namespace "OMSApp.BLL.Services" idi, "OMSApp.API.BLL.Services" olaraq düzəldildi.
// Program.cs-də "using OMSApp.API.BLL.Services;" yazılıb, köhnə namespace ilə bu class
// heç vaxt tapılmırdı (DI registration zamanı "ProductService tapılmadı" tipli xətaya səbəb olur,
// ya da iki fərqli ProductService class-ı eyni anda mövcud olduğundan qarışıqlıq yaranır).
namespace OMSApp.API.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IMapper mapper, IGenericRepository<Product> productRepository, ILogger<ProductService> logger)
        {
            _mapper = mapper;
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task AddAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
            _logger.LogInformation("Product added successfully: {ProductName}", product.Name);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete product with ID: {ProductId}", id);
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found.", id);
                return;
            }
            await _productRepository.DeleteAsync(product);
            await _productRepository.SaveChangesAsync();
            _logger.LogInformation("Product with ID {ProductId} deleted successfully.", id);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return productDtos;
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found.", id);
                return null;
            }
            var productDto = _mapper.Map<ProductDto>(product);
            return productDto;
        }

        public async Task UpdateAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveChangesAsync();
            _logger.LogInformation("Product updated successfully: {ProductName}", product.Name);
        }
    }
}
