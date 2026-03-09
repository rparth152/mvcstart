using Microsoft.AspNetCore.Mvc;
using mvcstart.Models;

namespace mvcstart.Controllers
{
    public class EmpController : Controller
    {
        public IActionResult Index()
        {
            //var e = new List<Emp>()
            //{
            //    new Emp {ID=101,name="parth",salary=1000 },
            //    new Emp {ID=102,name="Jay",salary=2000 },

            //};
            //ViewData["Data"] = e;
            //ViewData["msg"] = "mess from viewdsta";
            return View();
            //TempData["msg"] = "this is tempdata";
        }
        public IActionResult About() {
            ViewBag.msg = "mess from viewbag";
            var e = new List<Emp>()
            {
                new Emp {ID=101,name="parth",salary=1000 },
                new Emp {ID=102,name="Jay",salary=2000 },

            };
            ViewBag.emp = e;
            return View();
        }
    }
}
