using Microsoft.AspNetCore.Mvc;

namespace YHM_Store.Controllers
{
    public class HanyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
