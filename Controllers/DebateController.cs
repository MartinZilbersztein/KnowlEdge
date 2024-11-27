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
    public IActionResult CrearDebate()
    {
        ViewBag.Temas = Temas.ListarTemas();
        return View();
    }
    public IActionResult GuardarDebate(string nombre, string detalle, string? imagen, int tema)
    {
        Models.Debates.CrearDebate(nombre, detalle, imagen, tema);
        return RedirectToAction("Debate");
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