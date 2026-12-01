using GestPerso.DTOs;
using GestPerso.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestPerso.Controllers;

[ApiController]
[Route("api/postes")]
public class PosteController : ControllerBase
{
    private readonly IPosteService _service;

    public PosteController(IPosteService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<PosteDto>> ObtenirTous() => Ok(_service.ObtenirTous());

    [HttpGet("{id:int}")]
    public ActionResult<PosteDto> ObtenirParId(int id)
    {
        try { return Ok(_service.ObtenirParId(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost]
    public ActionResult<PosteDto> Creer(PosteDto dto)
    {
        try
        {
            var cree = _service.Creer(dto);
            return CreatedAtAction(nameof(ObtenirParId), new { id = cree.IdPoste }, cree);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public ActionResult<PosteDto> Modifier(int id, PosteDto dto)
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