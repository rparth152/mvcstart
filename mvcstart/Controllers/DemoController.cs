using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace mvcstart.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            //keep
            TempData["keepdata"] = "keepdata method";
            TempData.Keep("keepdata");
            TempData["msg"] = "temp data mess";
            //string Email = "xyz";
            //if (Email.Equals("xyz")) {
            //    TempData["email"] = "email exists";
            //    return RedirectToAction("About");
            //}
            return View();
        }
        public IActionResult About() {
            return View();
        }
        public IActionResult Contact() {
            return View();
        }
        public IActionResult Jay()
        {
            return View();
        }
    }
}
