using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class DebateController : Controller
{
    public IActionResult Debates()
    {
        ViewBag.Debates = Models.Debates.ListarDebates();
        ViewBag.Imagenes = Imagenes.ListarImagenes();
        ViewBag.Temas = Temas.ListarTemas();
        HeaderViewBag();
        return View();
    }
    public IActionResult Debate(int idDebate)
    {
        // ViewBag.Debate = Models.Debates.TraerDebate(idDebate);
        // ViewBag.Imagen = Imagenes.TraerImagen(idDebate);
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