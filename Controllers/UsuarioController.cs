using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System.Reflection.Metadata.Ecma335;

namespace KnowlEdge.Controllers;

public class UsuarioController : Controller
{
    [HttpPost]
    public IActionResult CrearCuenta(string nombreUsuario, string mail, string contraseña)
    {
        /*int sePudoCrear = */
        Usuarios.CrearCuenta(nombreUsuario, mail, contraseña);
        HeaderViewBag();
        /*if (sePudoCrear >= 1)
            return Json(new { sePudoAcceder = true });
        else
            return Json(new { sePudoAcceder = false });*/
        return RedirectToAction("Index", "Home");
    }
    [HttpPost]
    public IActionResult AccederCuenta(string mail, string contraseña)
    {
        bool exito = Usuarios.AccederCuenta(mail, contraseña);
        HeaderViewBag();
        if (exito)
        /*{
            return Json(new{sePudoAcceder=true});
        }
        else
            return Json(new { sePudoAcceder = false});*/

        {
            return RedirectToAction("Index", "Home");
        }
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
        if (Sesion.InicioSesion)
        {
            ViewBag.Nombre = Sesion.UsuarioActual.NombreUsuario;
            ViewBag.Apodo = Sesion.UsuarioActual.Apodo;
            ViewBag.Mail = Sesion.UsuarioActual.Mail;
            return View();
        }
        else return RedirectToAction("IniciarSesion");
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
    [HttpPost]
    public IActionResult EliminarCuenta()
    {
        HeaderViewBag();
        Sesion.CerrarSesion(Sesion.UsuarioActual);
        Usuarios.EliminarCuenta();

        return Json(new { sePudoCambiar = true });
    }
    public IActionResult CerrarSesion()
    {
        Usuarios.CerrarSesion();
        return RedirectToAction("IniciarSesion");
    }
    public IActionResult CambiarDatos(string? usuario, string? nombre, string? apodo, string? mail)
    {
        int sePudoCambiar = Usuarios.CambiarDatos(usuario, nombre, apodo, mail);
        if (sePudoCambiar == 1)
        {
            ViewBag.ClaseAlerta = "alert alert-success show";
            ViewBag.Mensaje = "¡Perfil actualizado!";
        }
        else
        {
            ViewBag.ClaseAlerta = "alert alert-danger show";
            ViewBag.Mensaje = "Error: mail o usuario ya usados por otra persona";
        }
        ViewBag.Nombre = Sesion.UsuarioActual.NombreUsuario;
        ViewBag.Apodo = Sesion.UsuarioActual.Apodo;
        ViewBag.Mail = Sesion.UsuarioActual.Mail;
        HeaderViewBag();
        return View("Perfil");

    }

    [HttpPost]
    public IActionResult CambiarContraseña(string contraseña)
    {
        HeaderViewBag();
        Usuarios.CambiarContraseña(contraseña);
        return Json(new { sePudoCambiar = true });
    }
}