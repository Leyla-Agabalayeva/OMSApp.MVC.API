using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OMSApp.API.BLL.Dtos;
using OMSApp.API.BLL.Services.Interfaces;
using OMSApp.API.DAL.Entities;

namespace OMSApp.API.UI.Controllers
{
    // [Authorize] - login olmayan istifadəçi bu controller-in heç bir action-una çata bilməz.
    // Bütün action-larda cari istifadəçinin ID-si UserManager vasitəsilə server tərəfdə təyin olunur,
    // heç vaxt client-dən gələn userId-yə etibar edilmir.
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(
            IOrderService orderService,
            IProductService productService,
            UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _productService = productService;
            _userManager = userManager;
        }

        // GET: /Orders  -> yalnız cari istifadəçinin sifarişləri
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var orders = await _orderService.GetOrdersForUserAsync(userId);
            return View(orders);
        }

        // GET: /Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var order = await _orderService.GetOrderDetailAsync(id, userId);

            // Sifariş tapılmasa VƏ YA başqasına aiddirsə service null qaytarır -> 404.
            // Bu sayədə başqasının sifariş ID-sini yazaraq "var/yox" məlumatını
            // belə əldə etmək mümkün olmur.
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: /Orders/Create
        public async Task<IActionResult> Create()
        {
            var products = await _productService.GetAllAsync();
            ViewBag.Products = products;
            return View();
        }

        // POST: /Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            var userId = _userManager.GetUserId(User)!;

            if (dto.Items == null || !dto.Items.Any(i => i.Quantity > 0))
            {
                ModelState.AddModelError(string.Empty, "Ən azı bir məhsul seçin və miqdar daxil edin.");
                var products = await _productService.GetAllAsync();
                ViewBag.Products = products;
                return View(dto);
            }

            // Miqdarı 0 olan sətirləri at
            dto.Items = dto.Items.Where(i => i.Quantity > 0).ToList();

            var (success, errorMessage, orderId) = await _orderService.CreateOrderAsync(userId, dto);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Sifariş yaradıla bilmədi.");
                var products = await _productService.GetAllAsync();
                ViewBag.Products = products;
                return View(dto);
            }

            TempData["Success"] = "Sifariş uğurla yaradıldı.";
            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        // POST: /Orders/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var (success, errorMessage) = await _orderService.DeleteOrderAsync(id, userId);

            if (!success)
            {
                // Başqasının sifarişini silməyə cəhd olsa da, eyni "tapılmadı" cavabı.
                return NotFound();
            }

            TempData["Success"] = "Sifariş silindi.";
            return RedirectToAction(nameof(Index));
        }
    }

}
