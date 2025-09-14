using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;

namespace MvcMusicStore.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly MusicStoreEntities _storeDB; // Контекст базы данных для музыкального магазина
        private readonly IHttpContextAccessor _httpContextAccessor;// Доступ к текущему HTTP-контексту
        const string PromoCode = "FREE";// Константа для промокода

        public CheckoutController(MusicStoreEntities storeDB, IHttpContextAccessor httpContextAccessor)
        {
            _storeDB = storeDB; 
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: /Checkout/AddressAndPayment
        //Отображает страницу адреса и оплаты
        public ActionResult AddressAndPayment()
        {
            return View();
        }

        // POST: /Checkout/AddressAndPayment
        //Обрабатывает данные адреса и оплаты
        [HttpPost]
        public ActionResult AddressAndPayment(Order order, string promoCode)
        {
            try
            {
                if (string.Equals(promoCode, PromoCode, StringComparison.OrdinalIgnoreCase) == false)
                {
                    ModelState.AddModelError("PromoCode", "Неверный промокод.");
                    return View(order);
                }

                order.Username = User.Identity.Name;
                order.OrderDate = DateTime.Now;

                _storeDB.Orders.Add(order);
                _storeDB.SaveChanges();

                var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor); 
                cart.CreateOrder(order);

                return RedirectToAction("Complete", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Произошла ошибка при обработке заказа.");
                return View(order);
            }
        }

        // GET: /Checkout/Complete
        //Отображает страницу завершения заказа
        public ActionResult Complete(int id)
        {
            bool isValid = _storeDB.Orders.Any(
                o => o.OrderId == id &&
                o.Username == User.Identity.Name);

            if (isValid)
            {
                return View(id);
            }
            else
            {
                return View("Error");
            }
        }
    }
}
