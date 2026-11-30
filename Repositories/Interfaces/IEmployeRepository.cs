
using System.Collections.Generic;
using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces
{
    public interface IEmployeRepository
    {
        void Ajouter(Employe employe);

        IEnumerable<Employe> ObtenirTous();

        Employe? ObtenirParMatricule(string matricule);

        bool Modifier(string matricule, Employe employe);

        bool Supprimer(string matricule);

        IEnumerable<Employe> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId);

        IEnumerable<Employe> Trier(
            string critere,
            bool ordreDecroissant);
    }
}
