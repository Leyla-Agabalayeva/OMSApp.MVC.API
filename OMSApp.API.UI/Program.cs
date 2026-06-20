using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OMSApp.API.BLL.Mappers;
using OMSApp.API.BLL.Services;
using OMSApp.API.BLL.Services.Interfaces;
using OMSApp.API.DAL.Data;
using OMSApp.API.DAL.Entities;
using OMSApp.API.DAL.Repositories;
using OMSApp.API.DAL.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// === DbContext ===
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// === AutoMapper ===
// "typeof(CustomProfile)" əvəzinə açıq Assembly overload-u istifadə olunur —
// bəzi AutoMapper/DI paket kombinasiyalarında Type overload-u qeyri-müəyyənlik yaradır.
builder.Services.AddAutoMapper(cfg => { }, typeof(CustomProfile).Assembly);

// === Identity ===
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.LogoutPath = "/Account/Logout";
});

// === Repositories (DAL) ===
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// === Services (BLL) ===
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// === MVC ===
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// VACİB: UseAuthentication mütləq UseAuthorization-dan əvvəl olmalıdır.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Orders}/{action=Index}/{id?}");

app.Run();
