
using System.Collections.Generic;
using System.Linq;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;

namespace GestPerso.Repositories
{
    public class EmployeRepository : IEmployeRepository
    {
        private readonly List<Employe> _employes;

        public EmployeRepository(List<Employe> employes)
        {
            _employes = employes;
        }

        public void Ajouter(Employe employe)
        {
            _employes.Add(employe);
        }

        public IEnumerable<Employe> ObtenirTous()
        {
            return _employes;
        }

        public Employe? ObtenirParMatricule(string matricule)
        {
            return _employes.FirstOrDefault(e =>
                e.Matricule == matricule);
        }

        public bool Modifier(string matricule, Employe employe)
        {
            var employeExistant = ObtenirParMatricule(matricule);

            if (employeExistant == null)
                return false;

            employeExistant.Nom = employe.Nom;
            employeExistant.Prenom = employe.Prenom;
            employeExistant.Email = employe.Email;
            employeExistant.Telephone = employe.Telephone;
            employeExistant.DateNaissance = employe.DateNaissance;
            employeExistant.DateEmbauche = employe.DateEmbauche;
            employeExistant.DepartementId = employe.DepartementId;
            employeExistant.PosteId = employe.PosteId;
            employeExistant.EquipeId = employe.EquipeId;

            return true;
        }

        public bool Supprimer(string matricule)
        {
            var employe = ObtenirParMatricule(matricule);

            if (employe == null)
                return false;

            _employes.Remove(employe);
            return true;
        }

        public IEnumerable<Employe> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId)
        {
            var resultat = _employes.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                resultat = resultat.Where(e =>
                    e.Matricule.Contains(recherche) ||
                    e.Nom.Contains(recherche) ||
                    e.Prenom.Contains(recherche));
            }

            if (departementId.HasValue)
                resultat = resultat.Where(e =>
                    e.DepartementId == departementId.Value);

            if (posteId.HasValue)
                resultat = resultat.Where(e =>
                    e.PosteId == posteId.Value);

            if (equipeId.HasValue)
                resultat = resultat.Where(e =>
                    e.EquipeId == equipeId.Value);

            return resultat.ToList();
        }
    }
}


