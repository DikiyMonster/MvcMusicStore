using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using MvcMusicStore.ViewModels;

namespace MvcMusicStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;// Управление операциями с пользователями
        private readonly SignInManager<User> _signInManager;// Управление операциями входа пользователей
        private readonly IHttpContextAccessor _httpContextAccessor; // Доступ к текущему HTTP-контексту
        private readonly MusicStoreEntities _storeDB; // Контекст базы данных для музыкального магазина

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IHttpContextAccessor httpContextAccessor, MusicStoreEntities storeDB)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor; 
            _storeDB = storeDB; 
        }

        // GET: /Account/Index
        // Отображает страницу индекса учетной записи
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        // GET: /Account/Register
        //Отображает страницу регистрации
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        // POST: /Account/Register
        //Обрабатывает регистрацию пользователя
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var modelState in ModelState)
                {
                    foreach (var error in modelState.Value.Errors)
                    {
                        Console.WriteLine($"Error in {modelState.Key}: {error.ErrorMessage}");
                    }
                }

                return View(model); 
            }

            User user = new User
            {
                Email = model.Email,
                UserName = model.Email,
                Year = model.Year
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
                Console.WriteLine(error.Description); 
            }

            return View(model); 
        }

        // GET: /Account/Login
        //Отображает страницу входа
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        //Обрабатывает вход пользователя
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    MigrateShoppingCart(model.Email);

                    if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return Redirect(model.ReturnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Неправильный логин и (или) пароль");
                }
            }
            return View(model);
        }
        // POST: /Account/Logout
        //Обрабатывает выход пользователя
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private void MigrateShoppingCart(string userName)
        {
            var cart = ShoppingCart.GetCart(_storeDB, _httpContextAccessor);
            cart.MigrateCart(userName);
        }
    }
}
