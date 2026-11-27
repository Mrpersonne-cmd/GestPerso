
using GestPerso.DTOs;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services
{
    public class EmployeService : IEmployeService
    {
        private readonly IEmployeRepository _employeRepository;

        public EmployeService(IEmployeRepository employeRepository)
        {
            _employeRepository = employeRepository;
        }

        // Ajouter un employé
        public void Ajouter(EmployeDto employeDto)
        {
            var employe = new Employe
            {
                Matricule = employeDto.Matricule,
                Nom = employeDto.Nom,
                Prenom = employeDto.Prenom,
                Email = employeDto.Email,
                Telephone = employeDto.Telephone,
                DateNaissance = employeDto.DateNaissance,
                DateEmbauche = employeDto.DateEmbauche,
                DepartementId = employeDto.DepartementId,
                PosteId = employeDto.PosteId,
                EquipeId = employeDto.EquipeId
            };

            _employeRepository.Ajouter(employe);
        }

        // Récupérer tous les employés
        public IEnumerable<EmployeDto> ObtenirTous()
        {
            return _employeRepository.ObtenirTous()
                .Select(e => ConvertirEnDto(e));
        }

        // Rechercher par matricule
        public EmployeDto? ObtenirParMatricule(string matricule)
        {
            var employe = _employeRepository.ObtenirParMatricule(matricule);

            if (employe == null)
                return null;

            return ConvertirEnDto(employe);
        }

        // Modifier un employé
        public bool Modifier(string matricule, EmployeDto employeDto)
        {
            var employe = new Employe
            {
                Matricule = matricule,
                Nom = employeDto.Nom,
                Prenom = employeDto.Prenom,
                Email = employeDto.Email,
                Telephone = employeDto.Telephone,
                DateNaissance = employeDto.DateNaissance,
                DateEmbauche = employeDto.DateEmbauche,
                DepartementId = employeDto.DepartementId,
                PosteId = employeDto.PosteId,
                EquipeId = employeDto.EquipeId
            };

            return _employeRepository.Modifier(matricule, employe);
        }

        // Supprimer un employé
        public bool Supprimer(string matricule)
        {
            return _employeRepository.Supprimer(matricule);
        }

        // Rechercher et filtrer
        public IEnumerable<EmployeDto> Rechercher(
            string? recherche,
            int? departementId,
            int? posteId,
            int? equipeId)
        {
            return _employeRepository.Rechercher(
                recherche,
                departementId,
                posteId,
                equipeId)
                .Select(e => ConvertirEnDto(e));
        }

        // Convertir un modèle Employe en EmployeDto
        private static EmployeDto ConvertirEnDto(Employe employe)
        {
            return new EmployeDto
            {
                Matricule = employe.Matricule,
                Nom = employe.Nom,
                Prenom = employe.Prenom,
                Email = employe.Email,
                Telephone = employe.Telephone,
                DateNaissance = employe.DateNaissance,
                DateEmbauche = employe.DateEmbauche,
                DepartementId = employe.DepartementId,
                PosteId = employe.PosteId,
                EquipeId = employe.EquipeId
            };
        }
    }
}
