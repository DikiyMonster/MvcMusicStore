using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;

namespace MvcMusicStore.ViewComponents
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities _context; // Контекст базы данных для доступа к данным о жанрах

        public GenreMenuViewComponent(MusicStoreEntities context)
        {
            _context = context;
        }

        // Метод для вызова компонента представления
        public IViewComponentResult Invoke()
        {
            var genres = _context.Genres.ToList();
            return View(genres);
        }
    }
}
