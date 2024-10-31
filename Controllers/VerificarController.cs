using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class VerificarController : Controller
{
    public IActionResult VerificarNoticia()
    {
        return View();
    }
}