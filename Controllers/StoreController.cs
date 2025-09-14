using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Models;
using System.Linq;

namespace MvcMusicStore.Controllers
{
    public class StoreController : Controller
    {
        private readonly MusicStoreEntities _storeDB;  // Контекст базы данных для работы с музыкальным магазином

        public StoreController(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }

        // GET: /Store/
        // Отображает список жанров
        public IActionResult Index()
        {
            var genres = _storeDB.Genres.ToList();
            return View(genres);
        }

        // GET: /Store/Browse?genre=Disco
        // Отображает альбомы выбранного жанра
        public IActionResult Browse(string genre)
        {
            var genreModel = _storeDB.Genres
                .Include(g => g.Albums)
                .Single(g => g.Name == genre);

            return View(genreModel);
        }

        // GET: /Store/Details/5
        // Отображает детали альбома по ID
        public IActionResult Details(int id)
        {
            var album = _storeDB.Albums
                .Include(a => a.Genre) 
                .Include(a => a.Artist) 
                .SingleOrDefault(a => a.AlbumId == id);
            return View(album);
        }
    }
}

