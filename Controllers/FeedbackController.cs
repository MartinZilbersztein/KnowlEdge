using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class FeedbackController : Controller
{
    public IActionResult Reportar(){
        HeaderViewBag();
        return View();
    }
    public IActionResult SugerenciasView(){
        HeaderViewBag();
        return View("Sugerencias");
    }
    public IActionResult EnviarSugerencia(string titulo, string contenido){
        HeaderViewBag();
        Sugerencias.CrearSugerencia(titulo, contenido);
        return RedirectToAction("Index", "Home");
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