using OfficeResources.Repository;
using ShoppingSessionSystem.Repository.Implementations;
using ShoppingSessionSystem.Repository.Interfaces;
using ShoppingSessionSystem.Repository.Interfaces.Order;
using ShoppingSessionSystem.Repository.Interfaces.Product;
using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Repository.Interfaces.User;
using ShoppingSessionSystem.Services.Implementations;
using ShoppingSessionSystem.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IShopRepository, ShopRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISessionService, SessionService>();

ConnectionFactory.Initialize(builder.Configuration.GetConnectionString("DefaultConnection"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();