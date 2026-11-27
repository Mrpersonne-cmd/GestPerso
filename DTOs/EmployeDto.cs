
using System;

namespace GestPerso.DTOs
{
    public class EmployeDto
    {
        public string Matricule { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Telephone { get; set; } = string.Empty;

        public DateTime DateNaissance { get; set; }

        public DateTime DateEmbauche { get; set; }

        public int DepartementId { get; set; }

        public int PosteId { get; set; }

        public int? EquipeId { get; set; }
    }
}
