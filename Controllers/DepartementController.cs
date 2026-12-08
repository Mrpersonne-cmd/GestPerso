using GestPerso.DTOs;
using GestPerso.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestPerso.Controllers;

[ApiController]
[Route("api/departements")]
public class DepartementController : ControllerBase
{
    private readonly IDepartementService _service;

    public DepartementController(IDepartementService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<DepartementDto>> ObtenirTous() => Ok(_service.ObtenirTous());

    [HttpGet("{id:int}")]
    public ActionResult<DepartementDto> ObtenirParId(int id)
    {
        try { return Ok(_service.ObtenirParId(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost]
    public ActionResult<DepartementDto> Creer(DepartementDto dto)
    {
        try
        {
            var cree = _service.Creer(dto);
            return CreatedAtAction(nameof(ObtenirParId), new { id = cree.IdDepartement }, cree);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public ActionResult<DepartementDto> Modifier(int id, DepartementDto dto)
    {
        try { return Ok(_service.Modifier(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Supprimer(int id)
    {
        try
        {
            _service.Supprimer(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}