using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Http;

namespace MvcMusicStore.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities _storeDB; // Контекст базы данных для доступа к данным
        private readonly IHttpContextAccessor _httpContextAccessor; // Доступ к текущему контексту HTTP

        public CartSummaryViewComponent(MusicStoreEntities storeDB, IHttpContextAccessor httpContextAccessor)
        {
            _storeDB = storeDB;
            _httpContextAccessor = httpContextAccessor;
        }

        // Метод для вызова компонента представления
        public IViewComponentResult Invoke()
        {
            var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor);
            var cartCount = cart.GetCount();
            ViewData["CartCount"] = cartCount; 
            return View();
        }
    }
}
