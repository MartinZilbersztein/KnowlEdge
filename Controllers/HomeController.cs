using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    //Ir a views (sólo ViewBags, sin lógica)
    public IActionResult Index()
    {
        //ESTO NO FUNCIONA
        // ViewBag.Foto = Usuarios.TraerImagen(); 
        return View();
    }
    public IActionResult SobreNosotros()
    {
        return View();
    }

    public IActionResult FuentesConfiables(){
        ViewBag.Fuentes = Fuentes.mostrarFuentes();
        return View();
    }

    public IActionResult Campanias(){
        return View();
    }

    public IActionResult Juegos(){
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult VistaDePrueba()
    {
        return View();
    }
}