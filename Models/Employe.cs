
using System;

namespace GestPerso.Models
{
    public class Employe
    {
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; }
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int IdDepartement { get; set; }
        public int IdPoste { get; set; }
        public int? IdEquipe { get; set; }

        public void ModifierInformations(
            string nom,
            string prenom,
            DateTime dateNaissance,
            string adresse,
            string telephone,
            string email)
        {
            Nom = nom;
            Prenom = prenom;
            DateNaissance = dateNaissance;
            Adresse = adresse;
            Telephone = telephone;
            Email = email;
        }

        public void AffecterDepartement(int departementId)
        {
            IdDepartement = departementId;
        }

        public void AffecterPoste(int posteId)
        {
            IdPoste = posteId;
        }

        public void AffecterEquipe(int equipeId)
        {
            IdEquipe = equipeId;
        }
    }
}
