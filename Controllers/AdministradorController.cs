using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System.Data;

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
        if (!verificarAutorizacion() || verificarAutorizacion() == null)
        {
           return RedirectToAction("noautorizado");
        }
        else
        return View();
    }
    public IActionResult usuariosMasBuscan()
    {
        ViewBag.UsuariosBusquedas = UsuariosXNoticias.TraerUsuariosMasBusquedas();
        HeaderViewBag();
        if (!verificarAutorizacion() || verificarAutorizacion() == null)
        {
           return RedirectToAction("noautorizado");
        }
         else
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
    public bool verificarAutorizacion()
    {
        return Sesion.esAdministrador();
    }
    public IActionResult noautorizado()
    {
        HeaderViewBag();
        return View();
    }

}