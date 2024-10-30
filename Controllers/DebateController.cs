using Microsoft.AspNetCore.Mvc;

namespace KnowlEdge.Controllers;

public class DebateController : Controller
{
    public IActionResult Debates()
    {
        return View();
    }
    public IActionResult Debate()
    {
        return View();
    }
}