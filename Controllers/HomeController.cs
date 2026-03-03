using JQuery.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JQuery.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly List<int> ?list = new List<int>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public List<int> Save(List<int> arr1)
        {
            for(int i = 0; i < arr1.Count; i++)
            {
                list.Add(arr1[i]);
            }
            return list;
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
