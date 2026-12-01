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
    public ActionResult<IEnumerable<DepartementDto>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<DepartementDto> GetById(int id)
    {
        try { return Ok(_service.GetById(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost]
    public ActionResult<DepartementDto> Create(DepartementDto dto)
    {
        try
        {
            var cree = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = cree.IdDepartement }, cree);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public ActionResult<DepartementDto> Update(int id, DepartementDto dto)
    {
        try { return Ok(_service.Update(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            _service.Delete(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}