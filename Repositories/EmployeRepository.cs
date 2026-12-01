
using System;
using System.Collections.Generic;
using System.Linq;
using GestPerso.Data;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;

namespace GestPerso.Repositories
{
    public class EmployeRepository : IEmployeRepository
    {
        // Utilisation du stockage partagé
        private readonly InMemoryDataStore _store;

        public EmployeRepository(InMemoryDataStore store)
        {
            _store = store;
        }

        // Ajouter un employé
        public void Ajouter(Employe employe)
        {
            _store.Employes.Add(employe);
        }

        // Récupérer tous les employés
        public IEnumerable<Employe> ObtenirTous()
        {
            return _store.Employes.ToList();
        }

        // Rechercher un employé par matricule
        public Employe? ObtenirParMatricule(string matricule)
        {
            return _store.Employes.FirstOrDefault(e =>
                e.Matricule == matricule);
        }

        // Modifier les informations d'un employé
        public bool Modifier(string matricule, Employe employe)
        {
            var employeExistant = ObtenirParMatricule(matricule);

            if (employeExistant == null)
                return false;

            employeExistant.Nom = employe.Nom;
            employeExistant.Prenom = employe.Prenom;
            employeExistant.DateNaissance = employe.DateNaissance;
            employeExistant.Adresse = employe.Adresse;
            employeExistant.Telephone = employe.Telephone;
            employeExistant.Email = employe.Email;
            employeExistant.IdDepartement = employe.IdDepartement;
            employeExistant.IdPoste = employe.IdPoste;
            employeExistant.IdEquipe = employe.IdEquipe;

            return true;
        }

        // Supprimer un employé
        public bool Supprimer(string matricule)
        {
            var employe = ObtenirParMatricule(matricule);

            if (employe == null)
                return false;

            _store.Employes.Remove(employe);

            return true;
        }

        // Rechercher et filtrer les employés
        public IEnumerable<Employe> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId)
        {
            var resultat = _store.Employes.AsEnumerable();

            // Recherche par matricule, nom ou prénom
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                resultat = resultat.Where(e =>
                    e.Matricule.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase) ||
                    e.Nom.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase) ||
                    e.Prenom.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Filtrer par département
            if (departementId.HasValue)
            {
                resultat = resultat.Where(e =>
                    e.IdDepartement == departementId.Value);
            }

            // Filtrer par poste
            if (posteId.HasValue)
            {
                resultat = resultat.Where(e =>
                    e.IdPoste == posteId.Value);
            }

            // Filtrer par équipe
            if (equipeId.HasValue)
            {
                resultat = resultat.Where(e =>
                    e.IdEquipe == equipeId.Value);
            }

            return resultat.ToList();
        }

        // Trier les employés
        public IEnumerable<Employe> Trier(
            string critere,
            bool ordreDecroissant)
        {
            if (string.IsNullOrWhiteSpace(critere))
                throw new ArgumentException(
                    "Le critère de tri est obligatoire.");

            var employes = _store.Employes.AsEnumerable();

            switch (critere.Trim().ToLowerInvariant())
            {
                case "nom":
                    return ordreDecroissant
                        ? employes.OrderByDescending(e => e.Nom,
                            StringComparer.OrdinalIgnoreCase).ToList()
                        : employes.OrderBy(e => e.Nom,
                            StringComparer.OrdinalIgnoreCase).ToList();

                case "prenom":
                    return ordreDecroissant
                        ? employes.OrderByDescending(e => e.Prenom,
                            StringComparer.OrdinalIgnoreCase).ToList()
                        : employes.OrderBy(e => e.Prenom,
                            StringComparer.OrdinalIgnoreCase).ToList();

                case "matricule":
                    return ordreDecroissant
                        ? employes.OrderByDescending(e => e.Matricule,
                            StringComparer.OrdinalIgnoreCase).ToList()
                        : employes.OrderBy(e => e.Matricule,
                            StringComparer.OrdinalIgnoreCase).ToList();

                case "datenaissance":
                    return ordreDecroissant
                        ? employes.OrderByDescending(e => e.DateNaissance).ToList()
                        : employes.OrderBy(e => e.DateNaissance).ToList();

                default:
                    throw new ArgumentException(
                        "Critère invalide. Utilisez nom, prenom, matricule ou datenaissance.");
            }
        }
    }
}
