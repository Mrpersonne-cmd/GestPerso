
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using GestPerso.DTOs;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services
{
    public class EmployeService : IEmployeService
    {
        private readonly IEmployeRepository _employeRepository;
        private readonly IDepartementRepository _departementRepository;
        private readonly IPosteRepository _posteRepository;
        private readonly IEquipeRepository _equipeRepository;

        public EmployeService(
            IEmployeRepository employeRepository,
            IDepartementRepository departementRepository,
            IPosteRepository posteRepository,
            IEquipeRepository equipeRepository)
        {
            _employeRepository = employeRepository;
            _departementRepository = departementRepository;
            _posteRepository = posteRepository;
            _equipeRepository = equipeRepository;
        }

        // Ajouter un employé
        public void Ajouter(EmployeDto employeDto)
        {
            if (employeDto == null)
                throw new ArgumentNullException(nameof(employeDto));

            ValiderInformations(employeDto);

            // Vérifier l'unicité du matricule
            if (_employeRepository.ObtenirParMatricule(
                employeDto.Matricule) != null)
            {
                throw new InvalidOperationException(
                    "Ce matricule existe déjà.");
            }

            // RG04 : vérifier que le département existe
            if (!_departementRepository.Existe(employeDto.IdDepartement))
            {
                throw new InvalidOperationException(
                    "Le département spécifié n'existe pas.");
            }

            // RG05 : vérifier que le poste existe
            if (!_posteRepository.Existe(employeDto.IdPoste))
            {
                throw new InvalidOperationException(
                    "Le poste spécifié n'existe pas.");
            }

            // RG13 : vérifier que l'équipe existe si elle est renseignée
            if (employeDto.IdEquipe.HasValue &&
                !_equipeRepository.Existe(employeDto.IdEquipe.Value))
            {
                throw new InvalidOperationException(
                    "L'équipe spécifiée n'existe pas.");
            }

            var employe = ConvertirEnModele(employeDto);

            _employeRepository.Ajouter(employe);
        }

        // Récupérer tous les employés
        public IEnumerable<EmployeDto> ObtenirTous()
        {
            return _employeRepository.ObtenirTous()
                .Select(ConvertirEnDto);
        }

        // Rechercher un employé par matricule
        public EmployeDto? ObtenirParMatricule(string matricule)
        {
            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentException(
                    "Le matricule est obligatoire.");

            var employe =
                _employeRepository.ObtenirParMatricule(matricule);

            return employe == null
                ? null
                : ConvertirEnDto(employe);
        }

        // Modifier un employé
        public bool Modifier(string matricule, EmployeDto employeDto)
        {
            if (employeDto == null)
                throw new ArgumentNullException(nameof(employeDto));

            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentException(
                    "Le matricule est obligatoire.");

            ValiderInformations(employeDto);

            // Vérifier que l'employé existe
            var employeExistant =
                _employeRepository.ObtenirParMatricule(matricule);

            if (employeExistant == null)
                return false;

            // RG04 : vérifier que le département existe
            if (!_departementRepository.Existe(employeDto.IdDepartement))
            {
                throw new InvalidOperationException(
                    "Le département spécifié n'existe pas.");
            }

            // RG05 : vérifier que le poste existe
            if (!_posteRepository.Existe(employeDto.IdPoste))
            {
                throw new InvalidOperationException(
                    "Le poste spécifié n'existe pas.");
            }

            // RG13 : vérifier que l'équipe existe si elle est renseignée
            if (employeDto.IdEquipe.HasValue &&
                !_equipeRepository.Existe(employeDto.IdEquipe.Value))
            {
                throw new InvalidOperationException(
                    "L'équipe spécifiée n'existe pas.");
            }

            // Conserver le matricule de l'employé
            var employe = ConvertirEnModele(employeDto);
            employe.Matricule = matricule;

            return _employeRepository.Modifier(matricule, employe);
        }

        // Supprimer un employé
        public bool Supprimer(string matricule)
        {
            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentException(
                    "Le matricule est obligatoire.");

            return _employeRepository.Supprimer(matricule);
        }

        // Rechercher et filtrer les employés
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
                .Select(ConvertirEnDto);
        }

        // Trier les employés
        public IEnumerable<EmployeDto> Trier(
            string critere,
            bool ordreDecroissant)
        {
            return _employeRepository.Trier(
                critere,
                ordreDecroissant)
                .Select(ConvertirEnDto);
        }

        // Vérifier les informations obligatoires
        private static void ValiderInformations(EmployeDto employeDto)
        {
            if (string.IsNullOrWhiteSpace(employeDto.Matricule))
                throw new ArgumentException(
                    "Le matricule est obligatoire.");

            if (string.IsNullOrWhiteSpace(employeDto.Nom))
                throw new ArgumentException(
                    "Le nom est obligatoire.");

            if (string.IsNullOrWhiteSpace(employeDto.Prenom))
                throw new ArgumentException(
                    "Le prénom est obligatoire.");

            // Vérifier l'adresse e-mail uniquement si elle est renseignée
            if (!string.IsNullOrWhiteSpace(employeDto.Email))
            {
                try
                {
                    var adresse = new MailAddress(employeDto.Email);

                    if (adresse.Address != employeDto.Email)
                        throw new ArgumentException(
                            "L'adresse e-mail est invalide.");
                }
                catch (FormatException)
                {
                    throw new ArgumentException(
                        "L'adresse e-mail est invalide.");
                }
            }
        }

        // Convertir EmployeDto en Employe
        private static Employe ConvertirEnModele(
            EmployeDto employeDto)
        {
            return new Employe
            {
                Matricule = employeDto.Matricule,
                Nom = employeDto.Nom,
                Prenom = employeDto.Prenom,
                DateNaissance = employeDto.DateNaissance,
                Adresse = employeDto.Adresse,
                Telephone = employeDto.Telephone,
                Email = employeDto.Email,
                IdDepartement = employeDto.IdDepartement,
                IdPoste = employeDto.IdPoste,
                IdEquipe = employeDto.IdEquipe
            };
        }

        // Convertir Employe en EmployeDto
        private static EmployeDto ConvertirEnDto(Employe employe)
        {
            return new EmployeDto
            {
                Matricule = employe.Matricule,
                Nom = employe.Nom,
                Prenom = employe.Prenom,
                DateNaissance = employe.DateNaissance,
                Adresse = employe.Adresse,
                Telephone = employe.Telephone,
                Email = employe.Email,
                IdDepartement = employe.IdDepartement,
                IdPoste = employe.IdPoste,
                IdEquipe = employe.IdEquipe
            };
        }
    }
}
