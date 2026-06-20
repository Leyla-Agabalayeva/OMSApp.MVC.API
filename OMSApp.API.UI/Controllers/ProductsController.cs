using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMSApp.API.BLL.Services.Interfaces;

namespace OMSApp.API.UI.Controllers
{
    // DİQQƏT: bu fayl əvvəl [ApiController]/ControllerBase əsaslı, hardcoded fake
    // cavablar qaytaran API controller idi (real verilənlər bazasına müraciət etmirdi).
    // İndi MVC View-based versiyaya qaytarıldı ki, /Products View-u real Product
    // siyahısını göstərsin.
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: /Products
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }
    }
}
