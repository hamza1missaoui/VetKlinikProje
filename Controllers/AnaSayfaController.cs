using Microsoft.AspNetCore.Mvc;

namespace VetKlinik.Controllers;

public class AnaSayfaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
