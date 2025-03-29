using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class AdministradorController : Controller
{
    private readonly ILogger<AdministradorController> _logger;

    public AdministradorController(ILogger<AdministradorController> logger)
    {
        _logger = logger;
    }
    
    public IActionResult masBuscadas()
    {
        ViewBag.NoticiasFrecuentes = Noticias.ListarNoticiasFrecuentes();
        ViewBag.PorcentajeNoticiasFalsas = Noticias.TraerPorcentajeFalsas();
        HeaderViewBag();
        return View();
    }
    public IActionResult usuariosMasBuscan()
    {
        ViewBag.UsuariosBusquedas = Usuarios.TraerUsuariosMasBusquedas();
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