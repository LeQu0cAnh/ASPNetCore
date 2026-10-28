using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SideWebsite.Models;

namespace SideWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Calendar()
        {
            return View();
        }
        public IActionResult Note()
        {
            return View();
        }
        public IActionResult Groupevent()
        {
            return View();
        }
        public IActionResult Moment()
        {
            return View();
        }
        public IActionResult Meme()
        {
            return View();
        }
        public IActionResult Wiki()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult Memmory()
        {
            return View();
        }
        public IActionResult Setting()
        {
            return View();
        }
        public IActionResult Game()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

