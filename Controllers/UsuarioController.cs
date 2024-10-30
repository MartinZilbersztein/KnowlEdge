using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class UsuarioController : Controller
{
    public IActionResult CrearCuenta(string nombreUsuario, string mail, string contraseña)
    {
        Usuarios.CrearCuenta(nombreUsuario, mail, contraseña);
        return View("Home/Index");
    }
    public IActionResult AccederCuenta()
    {
        return View("Home/Index");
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