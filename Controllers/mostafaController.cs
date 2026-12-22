using Microsoft.AspNetCore.Mvc;

namespace YHM_Store.Controllers;

public class MostafaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}