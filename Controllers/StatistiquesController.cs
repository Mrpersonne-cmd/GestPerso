using GestPerso.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestPerso.Controllers;

[ApiController]
[Route("api/statistiques")]
public class StatistiquesController : ControllerBase
{
    private readonly IStatistiquesService _service;

    public StatistiquesController(IStatistiquesService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.Calculer());
}