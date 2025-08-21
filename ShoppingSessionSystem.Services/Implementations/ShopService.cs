using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Services.DTOs.Shop;
using ShoppingSessionSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Implementations
{
    public class ShopService : IShopService
    {
        private readonly IShopRepository _shopRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IProductService _productService;

        public ShopService(
            IShopRepository shopRepository,
            ISessionRepository sessionRepository,
            IProductService productService)
        {
            _shopRepository = shopRepository;
            _sessionRepository = sessionRepository;
            _productService = productService;
        }

        public async Task<List<ShopInfo>> GetAvailableShopsAsync()
        {
            var shops = await _shopRepository.GetAllAsync();
            var activeSessions = await _sessionRepository.GetActiveSessions();
            var result = new List<ShopInfo>();

            foreach (var shop in shops)
            {
                result.Add(new ShopInfo
                {
                    ShopId = shop.ShopId,
                    ShopName = shop.ShopName,
                    HasActiveSession = activeSessions.Any(s => s.CurrentShop.ShopId == shop.ShopId)
                });
            }
            return result;
        }

        public async Task<ShopInfo> GetShopDetailsAsync(int shopId)
        {
            var shop = await _shopRepository.RetrieveAsync(shopId);
            var products = await _productService.GetShopProductsAsync(shopId);
            var activeSessions = await _sessionRepository.GetActiveSessions();

            return new ShopInfo
            {
                ShopId = shop.ShopId,
                ShopName = shop.ShopName,
                HasActiveSession = activeSessions.Any(s => s.CurrentShop.ShopId == shop.ShopId),
                AvailableProducts = products
            };
        }
    }

}
