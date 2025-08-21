using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShoppingSessionSystem.Repository;
using ShoppingSessionSystem.Repository.Implementations;
using ShoppingSessionSystem.Repository.Interfaces;
using OfficeResources.Repository;
using ShoppingSessionSystem.Repository.Interfaces.User;
using ShoppingSessionSystem.Repository.Interfaces.Product;
using ShoppingSessionSystem.Repository.Interfaces.Order;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Services.DTOs.Authentication;
using ShoppingSessionSystem.Services.Interfaces;
using ShoppingSessionSystem.Services.Implementations;
using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.DTOs.Session;

namespace ShoppingSessionSystem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString = configuration.GetConnectionString("DefaultConnection");

            ConnectionFactory.Initialize(connectionString);

            var services = new ServiceCollection();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IShopRepository, ShopRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ISessionRepository, SessionRepository>();

            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IShopService, ShopService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ISessionService, SessionService>();

            var serviceProvider = services.BuildServiceProvider();

            try
            {
                var authService = serviceProvider.GetRequiredService<IAuthenticationService>();
                var shopService = serviceProvider.GetRequiredService<IShopService>();
                var productService = serviceProvider.GetRequiredService<IProductService>();
                var sessionService = serviceProvider.GetRequiredService<ISessionService>();
                var orderService = serviceProvider.GetRequiredService<IOrderService>();


                Console.WriteLine("Welcome to Shopping Session System");
                Console.WriteLine("Please login:");
                Console.Write("Username: ");
                var username = Console.ReadLine();
                Console.Write("Password: ");
                var password = Console.ReadLine();

                var loginResult = await authService.LoginAsync(new LoginRequest
                {
                    Username = username,
                    Password = password
                });

                if (!loginResult.Success)
                {
                    Console.WriteLine($"Login failed: {loginResult.ErrorMessage}");
                    return;
                }

                Console.WriteLine($"\nLogged in as: {loginResult.Username} (Department: {loginResult.Department})");


                var shops = await shopService.GetAvailableShopsAsync();
                Console.WriteLine("\nAvailable Shops:");
                foreach (var shop in shops)
                {
                    Console.WriteLine($"ID: {shop.ShopId}, Name: {shop.ShopName}, Active Session: {(shop.HasActiveSession ? "Yes" : "No")}");
                }

                Console.Write("\nEnter Shop ID to create/join session: ");
                var shopId = int.Parse(Console.ReadLine());

                var shopDetails = await shopService.GetShopDetailsAsync(shopId);
                if (shopDetails.HasActiveSession)
                {
                    var activeSession = (await sessionService.GetActiveSessionsAsync())
                        .Sessions.FirstOrDefault(s => s.ShopId == shopId);

                    Console.WriteLine($"\nJoining existing session (ID: {activeSession.SessionId})");
                    Console.WriteLine($"Deadline: {activeSession.Deadline}, Current Total: {activeSession.CurrentTotal:C}");
                }
                else
                {
                    Console.WriteLine("\nCreating new shopping session");
                    Console.Write("Enter deadline (yyyy-MM-dd HH:mm): ");
                    var deadline = DateTime.Parse(Console.ReadLine());
                    Console.Write("Enter minimum order price: ");
                    var minPrice = double.Parse(Console.ReadLine());

                    var sessionResult = await sessionService.CreateSessionAsync(new CreateSessionRequest
                    {
                        OwnerId = loginResult.UserId.Value,
                        ShopId = shopId,
                        Deadline = deadline,
                        MinimumPrice = minPrice
                    });

                    Console.WriteLine($"Created new session with ID: {sessionResult.SessionId}");
                }

                var products = await productService.GetShopProductsAsync(shopId);
                Console.WriteLine("\nAvailable Products:");
                foreach (var product in products)
                {
                    Console.WriteLine($"ID: {product.ProductId}, Name: {product.ProductName}, Price: {product.Price:C}, Available: {product.QuantityAvailable}");
                }


                Console.WriteLine("\nCreating new order...");
                var orderResult = await orderService.CreateOrderAsync(new CreateOrderRequest
                {
                    UserId = loginResult.UserId.Value,
                    SessionId = 1
                });

                if (!orderResult.Success)
                {
                    Console.WriteLine($"Failed to create order: {orderResult.ErrorMessage}");
                    return;
                }

                bool addingProducts = true;
                while (addingProducts)
                {
                    Console.Write("\nEnter Product ID to add (0 to finish): ");
                    var productId = int.Parse(Console.ReadLine());

                    if (productId == 0)
                    {
                        addingProducts = false;
                        continue;
                    }

                    Console.Write("Enter quantity: ");
                    var quantity = int.Parse(Console.ReadLine());

                    var addResult = await orderService.AddProductToOrderAsync(
                        orderResult.OrderId.Value,
                        new AddProductToOrderRequest
                        {
                            ProductId = productId,
                            Quantity = quantity
                        });

                    if (!addResult.Success)
                    {
                        Console.WriteLine($"Failed to add product: {addResult.ErrorMessage}");
                    }
                    else
                    {
                        Console.WriteLine("Product added successfully!");
                    }
                }

                var orderDetails = await orderService.GetOrderDetailsAsync(orderResult.OrderId.Value);
                Console.WriteLine("\nYour Order Summary:");
                Console.WriteLine($"Order ID: {orderDetails.OrderId}");
                Console.WriteLine($"Session ID: {orderDetails.SessionId}");
                Console.WriteLine("Products:");
                foreach (var product in orderDetails.Products)
                {
                    Console.WriteLine($"- {product.ProductName}: {product.Quantity} x {product.Price:C} = {product.TotalPrice:C}");
                }
                Console.WriteLine($"Total: {orderDetails.OrderTotal:C}");

                var sessionDetails = await sessionService.GetSessionDetailsAsync(orderDetails.SessionId);
                Console.WriteLine("\nSession Status:");
                Console.WriteLine($"Shop: {sessionDetails.ShopName}");
                Console.WriteLine($"Deadline: {sessionDetails.Deadline}");
                Console.WriteLine($"Current Total: {sessionDetails.CurrentTotal:C}");
                Console.WriteLine($"Minimum Required: {sessionDetails.MinimumPrice:C}");
                Console.WriteLine($"Status: {sessionDetails.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError occurred: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}