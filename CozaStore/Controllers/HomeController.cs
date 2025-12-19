using Microsoft.AspNetCore.Mvc;

namespace CozaStore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
