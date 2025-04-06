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

    public async Task<IActionResult> Index()
    {
        Gemini servicio = new Gemini();
        string resultado = await servicio.GenerarTexto("dasasdsa");
        ViewBag.Respuesta = resultado;
        HeaderViewBag();
        ViewBag.Temas = Temas.ListarTemas();
        ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
        return View();
    }
   
    /*public IActionResult Index()
    {
        HeaderViewBag();
        ViewBag.Temas = Temas.ListarTemas();
        ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
        return View();
    }*/
    public IActionResult SobreNosotros()
    {
        HeaderViewBag();
        return View();
    }

    public IActionResult FuentesConfiables(){
        ViewBag.Fuentes = Fuentes.mostrarFuentes();
        HeaderViewBag();
        return View();
    }

    public IActionResult Campanias(){
        HeaderViewBag();
        return View();
    }

    public IActionResult Campania()
    {
        HeaderViewBag();
        return View();
    }

    public IActionResult Juegos(){
        HeaderViewBag();
        return View();
    }

    public IActionResult TerminosCondiciones(){
        HeaderViewBag();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult VistaDePrueba()
    {
        HeaderViewBag();
        return View();
    }

    public void HeaderViewBag()
    {
        ViewBag.InicioSesion = false;
        if (Sesion.InicioSesion)
        {
            ViewBag.Foto = Sesion.UsuarioActual.URLImagen;
            ViewBag.InicioSesion = true;
        }
    }
}