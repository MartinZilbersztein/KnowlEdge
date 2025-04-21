using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System;
using System.Collections;
using SerpApi;
using Newtonsoft.Json.Linq;
using System.Diagnostics;

namespace KnowlEdge.Controllers;

public class VerificarController : Controller
{
    public IActionResult VerificarNoticia(string noticia)
    {
        string resultados = BuscarNoticia(noticia);
        Console.WriteLine(resultados);
        ViewBag.texto = GeminiAPI.GenerarTexto("Te voy a mandar enlaces de noticias. Vos me tenés que decir si dicen lo mismo o no. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente. Devolvé un porcentaje de veracidad, basado en la coincidencia de las noticias. P.D.: no uses asteriscos ni modificadores de texto. Los links son " + resultados);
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
    public string BuscarNoticia(string noticia)
    {
        string apiKey = "15b5e8053628f8fc02a39c66f7c0477deb7d02b5205344af307e329225b7bd56";
        Hashtable ht = new Hashtable();
        
        ht.Add("q", "Boca le ganó a Estudiantes");
        ht.Add("location", "Buenos Aires, Argentina");
        ht.Add("hl", "es");
        ht.Add("gl", "ar");
        ht.Add("google_domain", "google.com.ar");
        GoogleSearch search = new GoogleSearch(ht, apiKey);
        JObject data = search.GetJson();
        JArray results = (JArray)data["organic_results"];        
        return results["link"].ToString();
    }
}