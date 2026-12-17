
using Microsoft.AspNetCore.Mvc;
using GestPerso.DTOs;
using GestPerso.Services.Interfaces;

namespace GestPerso.Controllers
{
    [ApiController]
    [Route("api/employes")]
    public class EmployeController : ControllerBase
    {
        private readonly IEmployeService _employeService;

        public EmployeController(IEmployeService employeService)
        {
            _employeService = employeService;
        }

        // GET : api/employes
        [HttpGet]
        public ActionResult<IEnumerable<EmployeDto>> ObtenirTous()
        {
            return Ok(_employeService.ObtenirTous());
        }

        // GET : api/employes/recherche
        [HttpGet("recherche")]
        public ActionResult<IEnumerable<EmployeDto>> Rechercher(
            [FromQuery] string? terme,
            [FromQuery] string? recherche,
            [FromQuery] int? departementId,
            [FromQuery] int? posteId,
            [FromQuery] int? equipeId)
        {
            var employes = _employeService.Rechercher(
                terme ?? recherche,
                departementId,
                posteId,
                equipeId);

            return Ok(employes);
        }

        // GET : api/employes/filtrer
        [HttpGet("filtrer")]
        public ActionResult<IEnumerable<EmployeDto>> Filtrer(
            [FromQuery] int? idDepartement,
            [FromQuery] int? idPoste,
            [FromQuery] int? idEquipe)
        {
            var employes = _employeService.Rechercher(
                null,
                idDepartement,
                idPoste,
                idEquipe);

            return Ok(employes);
        }

        // GET : api/employes/trier
        [HttpGet("trier")]
        public IActionResult Trier(
            [FromQuery] string critere,
            [FromQuery] string? ordre = "asc")
        {
            return Executer(() =>
            {
                bool ordreDecroissant = string.Equals(
                    ordre,
                    "desc",
                    StringComparison.OrdinalIgnoreCase);

                var employes = _employeService.Trier(critere, ordreDecroissant);
                return Ok(employes);
            });
        }

        // GET : api/employes/{matricule}
        [HttpGet("{matricule}")]
        public IActionResult ObtenirParMatricule(string matricule)
        {
            return Executer(() =>
            {
                var employe = _employeService.ObtenirParMatricule(matricule);

                if (employe == null)
                    return NotFound(new { message = "Employé introuvable." });

                return Ok(employe);
            });
        }

        // POST : api/employes
        [HttpPost]
        public IActionResult Ajouter([FromBody] EmployeDto employeDto)
        {
            return Executer(() =>
            {
                _employeService.Ajouter(employeDto);

                return CreatedAtAction(
                    nameof(ObtenirParMatricule),
                    new { matricule = employeDto.Matricule },
                    new { message = "Employé ajouté avec succès.", data = employeDto });
            });
        }

        // PUT : api/employes/{matricule}
        [HttpPut("{matricule}")]
        public IActionResult Modifier(
            string matricule,
            [FromBody] EmployeDto employeDto)
        {
            return Executer(() =>
            {
                var resultat = _employeService.Modifier(matricule, employeDto);

                if (!resultat)
                    return NotFound(new { message = "Employé introuvable." });

                return Ok(new { message = "Employé modifié avec succès.", data = employeDto });
            });
        }

        // DELETE : api/employes/{matricule}
        [HttpDelete("{matricule}")]
        public IActionResult Supprimer(string matricule)
        {
            return Executer(() =>
            {
                var resultat = _employeService.Supprimer(matricule);

                if (!resultat)
                    return NotFound(new { message = "Employé introuvable." });

                return Ok(new { message = "Employé supprimé avec succès." });
            });
        }

        // Convertit les exceptions du Service en réponses HTTP exploitables par ApiClient.
        private IActionResult Executer(Func<IActionResult> action)
        {
            try
            {
                return action();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
