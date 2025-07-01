using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System;
using System.Collections;
using SerpApi;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KnowlEdge.Controllers;

public class VerificarController : Controller
{
    public async Task<IActionResult> VerificarNoticia(string noticia)
    {
        List<dynamic> info = BuscarNoticia(noticia);
        dynamic[] resultados = GeminiAPI.GenerarJson("Te voy a mandar enlaces de noticias. Vos me tenés que decir, para cada uno, si el contenido da el mismo veredicto que lo que se estaba buscando, asegurándote de que no se contradigan entre sí. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente y el orden de las cosas en la oración. Si se mencionan fechas y años en la búsqueda, también tomalas en cuenta al momento de elaborar las respuestas, de lo contrario ignorá las fechas. Decime un porcentaje de veracidad, basado en los parámetros que te dije antes. Si en la búsqueda hay detalles que no se especifican en las noticias, pero la premisa principal coincide, ponele 90% de veracidad. Si la premisa principal coincide, pero hay algún detalle de la búsqueda que sea contradecido por las noticias, ponele 50% de veracidad. Si la premisa principal coincide pero las noticias tienen más detalles que la búsqueda, ponele 100% de veracidad. Si la premisa principal NO coincide, incluso aunque hayan detalles que sí, ponele 0% de veracidad. No uses asteriscos ni modificadores de texto. Devolvé exclusivamente un JSON que contenga un array de objetos, en donde cada objeto contiene el nombre de la fuente, un link al logo de la fuente (que te los voy a mandar después), una breve descripción (no más de 200 caracteres) del contenido de la noticia, mencionando el nombre de la fuente y hablando sobre la búsqueda también, pero sin mencionar si coinciden o no (eso ponelo en el porcentaje de veracidad) y el porcentaje de veracidad. Cada objeto debe tener este formato: { 'fuente': string, 'imagenFuente': string, 'descripcion': string, 'veracidad': int }. La búsqueda es: " + noticia + ". Los links, junto a sus respectivos logos, son:", info, noticia).Result;
        //string imagen = CustomSearchAPI.BuscarImagen(noticia).Result;
        int veracidad = 0;
        foreach (dynamic resultado in resultados) veracidad += (int)resultado.veracidad;
        veracidad /= resultados.Length;
        ViewBag.noticia = noticia;
        ViewBag.veracidad = veracidad;
        ViewBag.resultados = resultados;
        //ViewBag.imagen = imagen;
        HeaderViewBag();
        //Usuarios.AnadirBusqueda();
        string busqueda = GeminiAPI.GenerarBusqueda(resultados, noticia).Result;
        Console.WriteLine(busqueda);
        var relacionadas = BuscarNoticia(busqueda);
        dynamic[] noticiasRelacionadas = GeminiAPI.GenerarJson("Te voy a mandar enlaces de noticias. Elegí algunas y devolveme un array de objetos que contenga los atributos Nombre (de la noticia -no hace falta que sea muy general, e intentá que no se repita noticia tras noticia-) y una imagen que la caracterice, debe ser un link a una imagen real. Además, devolvé el atributo Link, con el enlace a la noticia. No tomes en consideración páginas como Wikipedia, del estilo de 'enciclopedia'. La noticia es " + busqueda + " y las noticias son:", relacionadas, busqueda).Result;
        ViewBag.Relacionadas = noticiasRelacionadas;
        string busquedaImagenPrincipal = GeminiAPI.GenerarBusquedaImagenPrincipal(noticia).Result;
        Console.WriteLine("la busqueda simplificada es " + busquedaImagenPrincipal);
        string imagen = await CustomSearchAPI.BuscarImagen(noticia);
        string[] imagenNoticiasRelacionadas = new string[noticiasRelacionadas.Length];
        for (int i = 0; i < noticiasRelacionadas.Length-1; i++)
        {
           Console.WriteLine(noticiasRelacionadas[i].Nombre);
           imagenNoticiasRelacionadas[i] = CustomSearchAPI.BuscarImagen(noticiasRelacionadas[i].Nombre).Result; 
        } 
        ViewBag.imagenNoticiasRelacionadas = imagenNoticiasRelacionadas;
        Console.WriteLine("la imagen es " + imagen);
        ViewBag.imagenPrincipal = imagen;
        return View();
    }

    public IActionResult VeryFakearNoticia(int id)
    {
        ViewBag.veracidad = VeryfakearNoticia.veracidad[id];
        ViewBag.imagenPrincipal = VeryfakearNoticia.imagenPrincipal[id];
        ViewBag.noticia = VeryfakearNoticia.noticia[id];
        dynamic[] resultados = new dynamic[11];
        for (int i = 0; i < 11; i++) resultados[i] = VeryfakearNoticia.resultados[id, i];
        ViewBag.resultados = resultados;
        dynamic[] relacionadas = new dynamic[11];
        for (int i = 0; i < 11; i++) relacionadas[i] = VeryfakearNoticia.relacionadas[id, i];
        ViewBag.Relacionadas = VeryfakearNoticia.relacionadas;
        HeaderViewBag();
        return View("VerificarNoticia");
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
        string apiKey = "3343bbf26add0d013f8b6b60e543e88d15d12473193b63af843d4c1aa0162948";
        Hashtable ht = new Hashtable();

        ht.Add("engine", "google");
        ht.Add("q", noticia);
        ht.Add("kl", "ar-es");
        GoogleSearch search = new GoogleSearch(ht, apiKey);
        JArray results;
        dynamic[] items;
        try
        {
            JObject data = search.GetJson();
            if (data["organic_results"] == null)
            {
                Console.WriteLine("No hay resultados en 'organic_results'.");
                return new List<dynamic>();
            }

            results = (JArray)data["organic_results"];
            items = results.Select(jv => (dynamic)jv).ToArray();
            // Resto del procesamiento...
        }
        catch (SerpApi.SerpApiSearchException ex)
        {
            Console.WriteLine($"Error en SerpApi: {ex.Message}");
            return new List<dynamic>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado: {ex.Message}");
            return new List<dynamic>();
        }



        /*JObject data = search.GetJson();
        Console.WriteLine("llegó a buscar");
        //JObject data = SerpAPI.Test(); //Eliminar esta línea y el model cuando usemos las búsquedas reales.
        JArray results = (JArray)data["organic_results"];
        dynamic[] items = results.Select(jv => (dynamic)jv).ToArray();*/
        List<dynamic> info = new List<dynamic>();
        foreach (dynamic item in items)
        {
            try
            {
                string link = item.link.ToString();
                if (!(link.Substring(8, 15) == "www.youtube.com" ||
                      link.Substring(8, 14) == "www.tiktok.com" ||
                      link.Substring(8, 15) == "www.twitter.com" ||
                      link.Substring(8, 9) == "www.x.com" ||
                      link.Substring(8, 16) == "www.facebook.com" ||
                      link.Substring(8, 17) == "www.instagram.com"))
                {
                    Console.WriteLine("entró a objeto");
                    dynamic objeto = new System.Dynamic.ExpandoObject();
                    objeto.link = link;

                    // Manejar potencial null o errores en "favicon"
                    objeto.logo = item.favicon != null ? item.favicon.ToString() : "undefined";

                    info.Add(objeto);
                }
            }
            catch (Exception ex)
            {
                // Registrar el error y continuar con el siguiente elemento
                Console.WriteLine($"Error procesando el elemento: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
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