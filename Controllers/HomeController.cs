using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System.Collections;
using SerpApi;
using Newtonsoft.Json.Linq;
using System.Diagnostics;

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
        string resultados = BuscarNoticia();
        string resultado = await GeminiAPI.GenerarTexto("Te voy a mandar enlaces de noticias. Vos me tenés que decir si dicen lo mismo o no. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente. Devolvé un porcentaje de veracidad, basado en la coincidencia de las noticias. Los links son "+ resultados + "  P.D.: no uses asteriscos ni modificadores de texto");
        ViewBag.Respuesta = resultado;
        HeaderViewBag();
        ViewBag.Temas = Temas.ListarTemas();
        // ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
        return View();
     }
     public string BuscarNoticia()//añadir string noticia
    {
        /*string apiKey = "15b5e8053628f8fc02a39c66f7c0477deb7d02b5205344af307e329225b7bd56";
        Hashtable ht = new Hashtable();
        
        ht.Add("q", "Boca le ganó a Estudiantes");
        ht.Add("location", "Buenos Aires, Argentina");
        ht.Add("hl", "es");
        ht.Add("gl", "ar");
        ht.Add("google_domain", "google.com.ar");
        GoogleSearch search = new GoogleSearch(ht, apiKey);
        JObject data = search.GetJson();*/
        JObject data = SerpAPI.Test(); //Eliminar esta línea y el model cuando usemos las búsquedas reales.
        JArray results = (JArray)data["organic_results"];
        dynamic[] items = results.Select(jv => (dynamic)jv).ToArray();
        string resultadosFinales = string.Empty;
        foreach(dynamic resultado in items) resultadosFinales += resultado.link + ", ";
        resultadosFinales = resultadosFinales.Remove(resultadosFinales.Length - 2);
        return resultadosFinales;
    }
   
    /*public IActionResult Index()
    {
        HeaderViewBag();
        // ViewBag.Temas = Temas.ListarTemas();
        // ViewBag.Noticias = Noticias.ListarNoticiasFrecuentes();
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