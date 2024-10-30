using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class FeedbackController : Controller
{
    public IActionResult Reportar(){
        return View();
    }
    public IActionResult Sugerencias(){
        return View();
    }
}