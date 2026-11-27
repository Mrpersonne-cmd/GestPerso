using System.Collections.Generic;
using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces
{
    public interface IEmployeRepository
    {
        // Ajouter un nouvel employé
        void Ajouter(Employe employe);

        // Récupérer tous les employés
        IEnumerable<Employe> ObtenirTous();

        // Rechercher un employé par son matricule
        Employe? ObtenirParMatricule(string matricule);

        // Modifier les informations d'un employé
        bool Modifier(string matricule, Employe employe);

        // Supprimer un employé
        bool Supprimer(string matricule);

        // Rechercher et filtrer les employés
        IEnumerable<Employe> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId);
    }
}