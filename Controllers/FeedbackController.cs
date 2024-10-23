using Microsoft.AspNetCore.Mvc;

namespace KnowlEdge.Controllers;

public class FeedbackController : Controller
{
    public IActionResult Reportar(string link){
        ViewBag.Link = link;
        return View();
    }
    public IActionResult Sugerencias(){
        return View();
    }
}