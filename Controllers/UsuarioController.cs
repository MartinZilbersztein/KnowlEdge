using Microsoft.AspNetCore.Mvc;

namespace KnowlEdge.Controllers;

public class UsuarioController : Controller
{
    public IActionResult CrearCuenta()
    {
        return View("Index");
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