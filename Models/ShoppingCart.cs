using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MvcMusicStore.Models
{
    public partial class ShoppingCart
    {
        private readonly MusicStoreEntities _storeDB;// Контекст базы данных для доступа к данным
        private readonly string ShoppingCartId; // Уникальный идентификатор корзины для текущего пользователя
        private const string CartSessionKey = "CartId"; // Ключ для хранения идентификатора корзины в сессии

        public ShoppingCart(MusicStoreEntities storeDB, IHttpContextAccessor httpContextAccessor)
        {
            _storeDB = storeDB;
            ShoppingCartId = GetCartId(httpContextAccessor.HttpContext);
        }

        public static ShoppingCart GetCart(MusicStoreEntities storeDB, IHttpContextAccessor httpContextAccessor)
        {
            return new ShoppingCart(storeDB, httpContextAccessor);
        }

        // Метод для добавления альбома в корзину
        public void AddToCart(Album album)
        {
            var cartItem = _storeDB.Carts.SingleOrDefault(c => c.CartId == ShoppingCartId && c.AlbumId == album.AlbumId);

            if (cartItem == null)
            {
                cartItem = new Cart
                {
                    AlbumId = album.AlbumId,
                    CartId = ShoppingCartId,
                    Count = 1,
                    DateCreated = DateTime.Now
                };
                _storeDB.Carts.Add(cartItem);
            }
            else
            {
                cartItem.Count++;
            }

            try
            {
                _storeDB.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Произошла ошибка при добавлении в корзину.", ex);
            }
        }

        // Метод для удаления альбома из корзины
        public int RemoveFromCart(int id)
        {
            var cartItem = _storeDB.Carts.SingleOrDefault(cart => cart.CartId == ShoppingCartId && cart.RecordId == id);
            int itemCount = 0;

            if (cartItem != null)
            {
                if (cartItem.Count > 1)
                {
                    cartItem.Count--;
                    itemCount = cartItem.Count;
                }
                else
                {
                    _storeDB.Carts.Remove(cartItem);
                }
                _storeDB.SaveChanges();
            }
            return itemCount;
        }

        // Метод для очистки корзины
        public void EmptyCart()
        {
            var cartItems = _storeDB.Carts.Where(cart => cart.CartId == ShoppingCartId);
            _storeDB.Carts.RemoveRange(cartItems);
            _storeDB.SaveChanges();
        }

        // Метод для получения всех элементов корзины
        public List<Cart> GetCartItems()
        {
            return _storeDB.Carts
                .Include(cart => cart.Album)
                .Where(cart => cart.CartId == ShoppingCartId)
                .ToList();

        }

        // Метод для получения общего количества элементов в корзине
        public int GetCount()
        {
            int? count = (from cartItems in _storeDB.Carts
                          where cartItems.CartId == ShoppingCartId
                          select (int?)cartItems.Count).Sum();
            return count ?? 0;
        }

        // Метод для получения общей стоимости элементов в корзине
        public decimal GetTotal()
        {
            decimal? total = (from cartItems in _storeDB.Carts
                              where cartItems.CartId == ShoppingCartId
                              select (int?)cartItems.Count * cartItems.Album.Price).Sum();
            return total ?? decimal.Zero;
        }

        // Метод для создания заказа на основе элементов в корзине
        public int CreateOrder(Order order)
        {
            decimal orderTotal = 0;
            var cartItems = GetCartItems();

            foreach (var item in cartItems)
            {
                var orderDetail = new OrderDetail
                {
                    AlbumId = item.AlbumId,
                    OrderId = order.OrderId,
                    UnitPrice = item.Album.Price,
                    Quantity = item.Count
                };
                orderTotal += (item.Count * item.Album.Price);
                _storeDB.OrderDetails.Add(orderDetail);
            }

            order.Total = orderTotal;
            _storeDB.SaveChanges();
            EmptyCart();
            return order.OrderId;
        }

        // Метод для получения идентификатора корзины из сессии
        private string GetCartId(HttpContext context)
        {
            if (context.Session.GetString(CartSessionKey) == null)
            {
                if (!string.IsNullOrWhiteSpace(context.User.Identity.Name))
                {
                    context.Session.SetString(CartSessionKey, context.User.Identity.Name);
                }
                else
                {
                    Guid tempCartId = Guid.NewGuid();
                    context.Session.SetString(CartSessionKey, tempCartId.ToString());
                }
            }
            return context.Session.GetString(CartSessionKey);
        }

        // Метод для миграции корзины к другому пользователю
        public void MigrateCart(string userName)
        {
            var shoppingCartItems = _storeDB.Carts.Where(c => c.CartId == ShoppingCartId).ToList();

            if (shoppingCartItems.Count > 0)
            {
                foreach (var item in shoppingCartItems)
                {
                    item.CartId = userName; 
                }

                try
                {
                    _storeDB.SaveChanges();
                }
                catch (Exception ex)
                {
                    throw new Exception("Ошибка при миграции корзины: " + ex.Message);
                }
            }
        }
    }
}