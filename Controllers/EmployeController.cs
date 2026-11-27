
using Microsoft.AspNetCore.Mvc;
using GestPerso.DTOs;
using GestPerso.Services.Interfaces;

namespace GestPerso.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeController : ControllerBase
    {
        private readonly IEmployeService _employeService;

        public EmployeController(IEmployeService employeService)
        {
            _employeService = employeService;
        }

        // GET : api/Employe
        [HttpGet]
        public ActionResult<IEnumerable<EmployeDto>> ObtenirTous()
        {
            return Ok(_employeService.ObtenirTous());
        }

        // GET : api/Employe/{matricule}
        [HttpGet("{matricule}")]
        public ActionResult<EmployeDto> ObtenirParMatricule(string matricule)
        {
            var employe = _employeService.ObtenirParMatricule(matricule);

            if (employe == null)
                return NotFound("Employé introuvable.");

            return Ok(employe);
        }

        // POST : api/Employe
        [HttpPost]
        public IActionResult Ajouter([FromBody] EmployeDto employeDto)
        {
            _employeService.Ajouter(employeDto);

            return Ok("Employé ajouté avec succès.");
        }

        // PUT : api/Employe/{matricule}
        [HttpPut("{matricule}")]
        public IActionResult Modifier(
            string matricule,
            [FromBody] EmployeDto employeDto)
        {
            var resultat = _employeService.Modifier(matricule, employeDto);

            if (!resultat)
                return NotFound("Employé introuvable.");

            return Ok("Employé modifié avec succès.");
        }

        // DELETE : api/Employe/{matricule}
        [HttpDelete("{matricule}")]
        public IActionResult Supprimer(string matricule)
        {
            var resultat = _employeService.Supprimer(matricule);

            if (!resultat)
                return NotFound("Employé introuvable.");

            return Ok("Employé supprimé avec succès.");
        }

        // GET : api/Employe/recherche
        [HttpGet("recherche")]
        public ActionResult<IEnumerable<EmployeDto>> Rechercher(
            [FromQuery] string? recherche,
            [FromQuery] int? departementId,
            [FromQuery] int? posteId,
            [FromQuery] int? equipeId)
        {
            var employes = _employeService.Rechercher(
                recherche,
                departementId,
                posteId,
                equipeId);

            return Ok(employes);
        }
    }
}
