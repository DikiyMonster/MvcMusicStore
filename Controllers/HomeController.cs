using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using System.Diagnostics;

namespace MvcMusicStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly MusicStoreEntities _storeDB;//  онтекст базы данных дл€ музыкального магазина

        public HomeController(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }
        // GET: /Home/Index
        // ќтображает главную страницу с топ-продажами
        public ActionResult Index()
        {
            var albums = GetTopSellingAlbums(5);
            return View(albums);
        }

        // ћетод дл€ получени€ списка самых продаваемых альбомов
        private List<Album> GetTopSellingAlbums(int count)
        {
            return _storeDB.Albums
                .OrderByDescending(a => a.OrderDetails.Count())
                .Take(count)
                .ToList();
        }
    }
}
