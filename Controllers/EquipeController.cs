using GestPerso.DTOs;
using GestPerso.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestPerso.Controllers;

[ApiController]
[Route("api/equipes")]
public class EquipeController : ControllerBase
{
    private readonly IEquipeService _service;

    public EquipeController(IEquipeService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ObtenirTous() =>
        Executer(() => Ok(_service.ObtenirTous()));

    [HttpGet("{id:int}")]
    public IActionResult ObtenirParId(int id) =>
        Executer(() => Ok(_service.ObtenirParId(id)));

    [HttpPost]
    public IActionResult Ajouter([FromBody] EquipeDto dto) =>
        Executer(() =>
        {
            var cree = _service.Ajouter(dto);
            return CreatedAtAction(nameof(ObtenirParId), new { id = cree.IdEquipe },
                new { message = "Équipe ajoutée avec succès", data = cree });
        });

    [HttpPut("{id:int}")]
    public IActionResult Modifier(int id, [FromBody] EquipeDto dto) =>
        Executer(() => Ok(new { message = "Équipe modifiée avec succès", data = _service.Modifier(id, dto) }));

    [HttpDelete("{id:int}")]
    public IActionResult Supprimer(int id) =>
        Executer(() =>
        {
            _service.Supprimer(id);
            return Ok(new { message = "Équipe supprimée avec succès" });
        });

    // Convertit les exceptions du Service en réponses HTTP lisibles par le Gestionnaire.
    private IActionResult Executer(Func<IActionResult> action)
    {
        try { return action(); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}