using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;

namespace KnowlEdge.Controllers;

public class AdministradorController : Controller
{
    private readonly ILogger<AdministradorController> _logger;

    public AdministradorController(ILogger<AdministradorController> logger)
    {
        _logger = logger;
    }
    


}