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
        List<dynamic> info = BuscarNoticia(noticia);
        dynamic[] resultados = GeminiAPI.GenerarJson(info, noticia).Result;
        //string imagen = CustomSearchAPI.BuscarImagen(noticia).Result;
        int veracidad = 0;
        foreach (dynamic resultado in resultados) veracidad += (int)resultado.veracidad;
        veracidad /= resultados.Length;
        ViewBag.noticia = noticia;
        ViewBag.veracidad = veracidad;
        ViewBag.resultados = resultados;
        //ViewBag.imagen = imagen;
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
    public dynamic BuscarNoticia(string noticia)
    {
        /*string apiKey = "15b5e8053628f8fc02a39c66f7c0477deb7d02b5205344af307e329225b7bd56";
        Hashtable ht = new Hashtable();

        ht.Add("engine", "google");
        ht.Add("q", noticia);
        ht.Add("kl", "ar-es");
        GoogleSearch search = new GoogleSearch(ht, apiKey);
        JObject data = search.GetJson();*/
        JObject data = SerpAPI.Test(); //Eliminar esta línea y el model cuando usemos las búsquedas reales.
        JArray results = (JArray)data["organic_results"];
        dynamic[] items = results.Select(jv => (dynamic)jv).ToArray();
        List<dynamic> info = new List<dynamic>();
        foreach (dynamic item in items)
        {
            string link = item.link.ToString();
            if (!(link.Substring(8, 15) == "www.youtube.com" ||
            link.Substring(8, 14) == "www.tiktok.com" ||
            link.Substring(8, 15) == "www.twitter.com" ||
            link.Substring(8, 9) == "www.x.com" ||
            link.Substring(8, 16) == "www.facebook.com" ||
            link.Substring(8, 17) == "www.instagram.com"))
            {
                dynamic objeto = new System.Dynamic.ExpandoObject();
                objeto.link = link;
                objeto.logo = item.favicon.ToString();
                info.Add(objeto);
            }
        }

        return info;
    }
    /*public async Task<ActionResult> BuscarImagenes(string q)
    {
        string apiKey = "15b5e8053628f8fc02a39c66f7c0477deb7d02b5205344af307e329225b7bd56";
        Hashtable ht = new Hashtable();

        ht.Add("engine", "google");
        ht.Add("q", "a Perón le robaron las manos");
        ht.Add("kl", "ar-es");
        GoogleSearch search = new GoogleSearch(ht, apiKey);
        JObject data = search.GetJson();
        JArray results = (JArray)data["inline_images"];
        HeaderViewBag();
        Console.WriteLine(data);
        
        // dynamic[] items = results.Select(jv => jv["original"].ToString()).ToArray();
        // ViewBag.Items = items;
        // foreach (var item in items) Console.WriteLine(item);
        return View();
        
    }*/
}