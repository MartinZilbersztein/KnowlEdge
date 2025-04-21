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

    // public async Task<IActionResult> Index()
    // {
    //     GeminiAPI servicio = new GeminiAPI();
    //     string resultado = await servicio.GenerarTexto("Te voy a mandar enlaces de noticias. Vos me tenés que decir si dicen lo mismo o no. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente. Devolvé un porcentaje de veracidad, basado en la coincidencia de las noticias. Los links son https://www.espn.com.ar/futbol/argentina/nota/_/id/14965308/newells-vs-boca-torneo-apertura-2025-equipo-fecha-hora-y-tv-en-vivo y https://www.infobae.com/deportes/2025/04/06/boca-juniors-recibira-a-barracas-con-el-objetivo-de-volver-a-ganar-en-el-torneo-apertura-hora-tv-y-formaciones/. P.D.: no uses asteriscos ni modificadores de texto");
    //     ViewBag.Respuesta = resultado;
    //     HeaderViewBag();
    //     ViewBag.Temas = Temas.ListarTemas();
    //     // ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
    //     return View();
    // }
   
    public IActionResult Index()
    {
        HeaderViewBag();
        // ViewBag.Temas = Temas.ListarTemas();
        // ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
        return View();
    }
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