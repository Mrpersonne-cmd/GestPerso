
using System.Collections.Generic;
using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces
{
    public interface IEmployeService
    {
        // Ajouter un employé
        void Ajouter(EmployeDto employeDto);

        // Récupérer tous les employés
        IEnumerable<EmployeDto> ObtenirTous();

        // Rechercher un employé par matricule
        EmployeDto? ObtenirParMatricule(string matricule);

        // Modifier un employé
        bool Modifier(string matricule, EmployeDto employeDto);

        // Supprimer un employé
        bool Supprimer(string matricule);

        // Rechercher et filtrer les employés
        IEnumerable<EmployeDto> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId);

        // Trier les employés
        IEnumerable<EmployeDto> Trier(
            string critere,
            bool ordreDecroissant);
    }
}
