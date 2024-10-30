using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class DebateController : Controller
{
    public IActionResult Debates()
    {
        ViewBag.Debates = Models.Debates.ListarDebates();
        ViewBag.Imagenes = Imagenes.ListarImagenes();
        return View();
    }
    public IActionResult Debate()
    {
        return View();
    }
}