
using Microsoft.AspNetCore.Mvc;
using GestPerso.DTOs;
using GestPerso.Services.Interfaces;
using System.Collections.Generic;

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
            var employes = _employeService.ObtenirTous();

            return Ok(new
            {
                message = "Liste des employés récupérée avec succès.",
                data = employes
            });
        }

        // GET : api/employes/{matricule}
        [HttpGet("{matricule}")]
        public ActionResult<EmployeDto> ObtenirParMatricule(string matricule)
        {
            var employe = _employeService.ObtenirParMatricule(matricule);

            if (employe == null)
            {
                return NotFound(new
                {
                    message = "Employé introuvable."
                });
            }

            return Ok(new
            {
                message = "Employé récupéré avec succès.",
                data = employe
            });
        }

        // POST : api/employes
        [HttpPost]
        public IActionResult Ajouter([FromBody] EmployeDto employeDto)
        {
            _employeService.Ajouter(employeDto);

            return Ok(new
            {
                message = "Employé ajouté avec succès."
            });
        }

        // PUT : api/employes/{matricule}
        [HttpPut("{matricule}")]
        public IActionResult Modifier(
            string matricule,
            [FromBody] EmployeDto employeDto)
        {
            var resultat = _employeService.Modifier(matricule, employeDto);

            if (!resultat)
            {
                return NotFound(new
                {
                    message = "Employé introuvable."
                });
            }

            return Ok(new
            {
                message = "Employé modifié avec succès."
            });
        }

        // DELETE : api/employes/{matricule}
        [HttpDelete("{matricule}")]
        public IActionResult Supprimer(string matricule)
        {
            var resultat = _employeService.Supprimer(matricule);

            if (!resultat)
            {
                return NotFound(new
                {
                    message = "Employé introuvable."
                });
            }

            return Ok(new
            {
                message = "Employé supprimé avec succès."
            });
        }

        // GET : api/employes/recherche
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

            return Ok(new
            {
                message = "Recherche effectuée avec succès.",
                data = employes
            });
        }

        // GET : api/employes/filtrer
        [HttpGet("filtrer")]
        public ActionResult<IEnumerable<EmployeDto>> Filtrer(
            [FromQuery] int? departementId,
            [FromQuery] int? posteId,
            [FromQuery] int? equipeId)
        {
            var employes = _employeService.Rechercher(
                null,
                departementId,
                posteId,
                equipeId);

            return Ok(new
            {
                message = "Filtrage effectué avec succès.",
                data = employes
            });
        }

        // GET : api/employes/trier
        [HttpGet("trier")]
        public ActionResult<IEnumerable<EmployeDto>> Trier(
            [FromQuery] string critere,
            [FromQuery] bool ordreDecroissant = false)
        {
            var employes = _employeService.Trier(
                critere,
                ordreDecroissant);

            return Ok(new
            {
                message = "Tri effectué avec succès.",
                data = employes
            });
        }
    }
}
