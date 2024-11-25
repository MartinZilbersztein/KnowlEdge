using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class UsuarioController : Controller
{
    public IActionResult CrearCuenta(string nombreUsuario, string mail, string contraseña)
    {
        Usuarios.CrearCuenta(nombreUsuario, mail, contraseña);
        return RedirectToAction("Index", "Home");
    }
    public IActionResult AccederCuenta(string mail, string contraseña)
    {
        bool exito = Usuarios.AccederCuenta(mail, contraseña);
        if (exito) {return RedirectToAction("Index", "Home");}
        else
        {
            ViewBag.error = "Correo electrónico o contraseña incorrectos.";
            return View("IniciarSesion");
        }
    }
    public IActionResult Registrarse()
    {
        return View();
    }
    public IActionResult IniciarSesion()
    {
        return View();
    }
    public IActionResult Perfil()
    {
        return View();
    }
}