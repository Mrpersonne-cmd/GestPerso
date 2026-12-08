
using System;

namespace GestPerso.DTOs
{
    public class EmployeDto
    {
        // Identité de l'employé
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;

        // Informations personnelles
        public DateTime DateNaissance { get; set; }
        public string Adresse { get; set; } = string.Empty;

        // Coordonnées
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Affectations
        public int IdDepartement { get; set; }
        public int IdPoste { get; set; }
        public int? IdEquipe { get; set; }
    }
}
