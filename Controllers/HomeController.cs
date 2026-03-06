using JQuery.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JQuery.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private static readonly List<List<string>> num = new List<List<string>>();

        private static readonly List<List<DateTime>> cal = new List<List<DateTime>>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Save(List<string> num1, List<DateTime> cal1)
        {
            num.Add(num1);
            cal.Add(cal1);
            return Json("Saved");
        }

        [HttpGet]
        public List<List<string>> GetNum()
        {
            return num;
        }

        [HttpGet]
        public List<List<DateTime>> GetCal()
        {
            return cal;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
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
