using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class UsuarioController : Controller
{
    public IActionResult CrearCuenta(string nombreUsuario, string mail, string contraseña)
    {
        Usuarios.CrearCuenta(nombreUsuario, mail, contraseña);
        HeaderViewBag();
        return RedirectToAction("Index", "Home");
    }
    public IActionResult AccederCuenta(string mail, string contraseña)
    {
        bool exito = Usuarios.AccederCuenta(mail, contraseña);
        HeaderViewBag();
        if (exito) {return RedirectToAction("Index", "Home");}
        else
        {
            ViewBag.error = "Correo electrónico o contraseña incorrectos.";
            return View("IniciarSesion");
        }
    }
    public IActionResult Registrarse()
    {
        HeaderViewBag();
        return View();
    }
    public IActionResult IniciarSesion()
    {
        HeaderViewBag();
        return View();
    }
    public IActionResult Perfil()
    {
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