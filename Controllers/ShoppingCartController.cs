using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using MvcMusicStore.ViewModels;
using Microsoft.AspNetCore.Http;

namespace MvcMusicStore.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly MusicStoreEntities _storeDB; // Контекст базы данных для работы с музыкальным магазином
        private readonly IHttpContextAccessor _httpContextAccessor;// Доступ к текущему контексту HTTP

        public ShoppingCartController(MusicStoreEntities storeDB, IHttpContextAccessor httpContextAccessor)
        {
            _storeDB = storeDB;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: /ShoppingCart
        // Отображает содержимое корзины
        public IActionResult Index()
        {
            var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor);
            var viewModel = new ShoppingCartViewModel
            {
                CartItems = cart.GetCartItems(),
                CartTotal = cart.GetTotal()
            };
            return View(viewModel);
        }

        // POST: /ShoppingCart/AddToCart
        // Добавляет альбом в корзину
        public IActionResult AddToCart(int id)
        {
            var addedAlbum = _storeDB.Albums.Single(album => album.AlbumId == id);
            var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor);
            cart.AddToCart(addedAlbum);

            return RedirectToAction("Index");
        }

        // POST: /ShoppingCart/RemoveFromCart
        // Удаляет альбом из корзины
        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor);
            int itemCount = cart.RemoveFromCart(id);

            if (itemCount == 0)
            {
                TempData["ErrorMessage"] = "Товар не найден в корзине.";
                return RedirectToAction("Index");
            }

            var cartItem = _storeDB.Carts.SingleOrDefault(item => item.RecordId == id);
            string albumName = cartItem?.Album?.Title ?? "Unknown item";
            TempData["Message"] = $"{albumName} был удален из вашей корзины покупок.";

            return RedirectToAction("Index");
        }

    }
}
