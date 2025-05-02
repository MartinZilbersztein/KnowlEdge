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
    public async Task<IActionResult> VerificarNoticia(string noticia)
    {
        List<string> links = BuscarNoticia(noticia);
        dynamic[] resultados = GeminiAPI.JSONParse(await GeminiAPI.GenerarTexto(links, noticia));
        int veracidad = 0;
        foreach (dynamic resultado in resultados) veracidad += (int)resultado.veracidad / resultados.Length;
        Console.WriteLine(veracidad);
        //ViewBag.texto = await GeminiAPI.GenerarTexto(prompt);
        HeaderViewBag();
        Usuarios.AnadirBusqueda();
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
    public List<string> BuscarNoticia(string noticia)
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
        List<string> links = new List<string>();
        foreach (dynamic item in items)
        {
            string link = item.link.ToString();
            if (!(link.Substring(0, 23) == "https://www.youtube.com" ||
            link.Substring(0, 22) == "https://www.tiktok.com" ||
            link.Substring(0, 23) == "https://www.twitter.com" ||
            link.Substring(0, 17) == "https://www.x.com" ||
            link.Substring(0, 25) == "https://www.instagram.com")) links.Add(link);
        }
        return links;
    }
}