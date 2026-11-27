
using System;

namespace GestPerso.Models
{
    public class Employe
    {
        // Identité de l'employé
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;

        // Coordonnées
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;

        // Informations professionnelles et personnelles
        public DateTime DateNaissance { get; set; }
        public DateTime DateEmbauche { get; set; }

        // Affectations
        public int DepartementId { get; set; }
        public int PosteId { get; set; }
        public int? EquipeId { get; set; }

        // Modifier les informations de l'employé
        public void ModifierInformations(
            string nom,
            string prenom,
            string email,
            string telephone,
            DateTime dateNaissance,
            DateTime dateEmbauche)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
            Telephone = telephone;
            DateNaissance = dateNaissance;
            DateEmbauche = dateEmbauche;
        }

        // Affecter un département
        public void AffecterDepartement(int departementId)
        {
            DepartementId = departementId;
        }

        // Affecter un poste
        public void AffecterPoste(int posteId)
        {
            PosteId = posteId;
        }

        // Affecter ou retirer une équipe
        public void AffecterEquipe(int? equipeId)
        {
            EquipeId = equipeId;
        }
    }
}
