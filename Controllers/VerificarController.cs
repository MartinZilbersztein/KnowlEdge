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
        List<string> resultados = BuscarNoticia(noticia);
        
        
        int contador = 0;
        while (contador < resultados.Count)
        {
            if (resultados[contador].Substring(0, 23) == "https://www.youtube.com") resultados.RemoveAt(contador);
            else if (resultados[contador].Substring(0, 22) == "https://www.tiktok.com") resultados.RemoveAt(contador);
            else if (resultados[contador].Substring(0, 23) == "https://www.twitter.com") resultados.RemoveAt(contador);
            else if (resultados[contador].Substring(0, 17) == "https://www.x.com") resultados.RemoveAt(contador);
            else if (resultados[contador].Substring(0, 25) == "https://www.instagram.com") resultados.RemoveAt(contador);
            else contador++;
        }
        foreach(string resultado in resultados) Console.WriteLine(resultado);
        
        
        // for(int i = 0; i < resultados.Count(); i++)
        // {
            
        //     Console.WriteLine(resultados[i].Substring(0, 23));
        //     if (resultados[i].Substring(0, 23) == "https://www.youtube.com") 
        //     {
        //         Console.WriteLine("ENTRÓ");
        //         resultados.RemoveAt(i);
        //     }
        //     Console.WriteLine(resultados[i]);
        // }
        ViewBag.texto = await GeminiAPI.GenerarTexto("Te voy a mandar enlaces de noticias. Ignorá los links que no puedas leer. Vos me tenés que decir si dicen lo mismo entre sí y si es lo que se estaba buscando, o son resultados a otra búsqueda. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente. Devolvé un porcentaje de veracidad, basado en la coincidencia de las noticias. P.D.: no uses asteriscos ni modificadores de texto. La búsqueda es: " + noticia + ". Los links son " + resultados);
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
        dynamic[] items = results.Select(jv => ((dynamic)jv)).ToArray();
        List<string> links = new List<string>();
        for(int i = 0; i < items.Length; i++) links.Add(items[i].link.ToString()); 
        return links;
    }
}