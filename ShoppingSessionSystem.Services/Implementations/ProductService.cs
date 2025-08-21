using ShoppingSessionSystem.Repository.Interfaces.Product;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.DTOs.Product;
using ShoppingSessionSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IShopRepository _shopRepository;

        public ProductService(
            IProductRepository productRepository,
            IShopRepository shopRepository)
        {
            _productRepository = productRepository;
            _shopRepository = shopRepository;
        }

        public async Task<List<ProductInfo>> GetShopProductsAsync(int shopId)
        {
            var products = await _productRepository.GetAvailableProducts(shopId);
            var shop = await _shopRepository.RetrieveAsync(shopId);

            return products.Select(p => new ProductInfo
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                QuantityAvailable = p.Quantity,
                Price = p.Price,
                ShopId = shop.ShopId,
                ShopName = shop.ShopName
            }).ToList();
        }

        public async Task<OrderResponse> UpdateProductStockAsync(UpdateProductStockRequest request)
        {
            var product = await _productRepository.RetrieveAsync(request.ProductId);
            if (product == null)
            {
                return new OrderResponse
                {
                    Success = false,
                    ErrorMessage = "Product not found"
                };
            }

            var newQuantity = product.Quantity + request.QuantityChange;
            if (newQuantity < 0)
            {
                return new OrderResponse
                {
                    Success = false,
                    ErrorMessage = "Insufficient stock"
                };
            }

            await _productRepository.UpdateStock(request.ProductId, request.QuantityChange);
            return new OrderResponse { Success = true };
        }
    }


}
