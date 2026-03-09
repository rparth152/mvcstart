using Microsoft.AspNetCore.Mvc;

namespace mvcstart.Controllers
{
    public class tempcontroller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
