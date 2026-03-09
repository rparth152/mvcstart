using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mvcstart.Models;

namespace mvcstart.Controllers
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
            //var e = new List<emp>()
            //{
            //    new emp {ID=101,name="parth",salary=1000 },
            //    new emp {ID=102,name="Jay",salary=2000 },

            //};
            //ViewData["Data"] = e;
            ViewData["msg"] = "mess from viewdsta";
            return View();
        }
        public IActionResult Test() {
            TempData["Message"] = "This is a message from the Test action.";
            return RedirectToAction("Index");
            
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
