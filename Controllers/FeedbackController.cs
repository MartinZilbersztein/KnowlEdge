using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class FeedbackController : Controller
{
    public IActionResult EnviarReportar(string noticia, string contenido){
        HeaderViewBag();
        Reportes.CrearReporte(noticia, contenido);
        return View();
    }
    public IActionResult ReportarView()
    {
        HeaderViewBag();
        if (Sesion.UsuarioActual.IdUsuario > 0)
        return View("Reportar");
        else
        return RedirectToAction("iniciarsesion", "Usuario");
    }
    public IActionResult SugerenciasView(){
        HeaderViewBag();
        if (Sesion.UsuarioActual.IdUsuario > 0)
        return View("Sugerencias");
        else
        return RedirectToAction("iniciarsesion", "Usuario");
    }
    [HttpPost]
    public IActionResult EnviarSugerencia(string titulo, string contenido){
        HeaderViewBag();
        Sugerencias.CrearSugerencia(titulo, contenido);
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