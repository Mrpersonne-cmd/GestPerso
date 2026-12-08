using GestPerso.DTOs;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services;

public class DepartementService : IDepartementService
{
    private readonly IDepartementRepository _departementRepository;
    private readonly IEmployeRepository _employeRepository;

    public DepartementService(
        IDepartementRepository departementRepository,
        IEmployeRepository employeRepository)
    {
        _departementRepository = departementRepository;
        _employeRepository = employeRepository;
    }

    public IEnumerable<DepartementDto> ObtenirTous() =>
        _departementRepository.ObtenirTous().Select(VersDto);

    public DepartementDto ObtenirParId(int idDepartement) =>
        VersDto(Trouver(idDepartement));

    public DepartementDto Creer(DepartementDto dto)
    {
        if (dto.IdDepartement <= 0)
            throw new ArgumentException("L'identifiant doit être un entier positif.");
        if (string.IsNullOrWhiteSpace(dto.Nom))
            throw new ArgumentException("Le nom ne peut pas être vide.");
        if (_departementRepository.Existe(dto.IdDepartement))
            throw new InvalidOperationException("Cet identifiant de département existe déjà.");

        var departement = new Departement
        {
            IdDepartement = dto.IdDepartement,
            Nom = dto.Nom.Trim()
        };
        _departementRepository.Ajouter(departement);
        return VersDto(departement);
    }

    public DepartementDto Modifier(int idDepartement, DepartementDto dto)
    {
        Trouver(idDepartement);
        if (string.IsNullOrWhiteSpace(dto.Nom))
            throw new ArgumentException("Le nom ne peut pas être vide.");

        _departementRepository.Modifier(
            idDepartement,
            new Departement { IdDepartement = idDepartement, Nom = dto.Nom.Trim() });

        return ObtenirParId(idDepartement);
    }

    public void Supprimer(int idDepartement)
    {
        Trouver(idDepartement);

        if (_employeRepository.ObtenirTous().Any(e => e.IdDepartement == idDepartement))
            throw new InvalidOperationException(
                "Suppression impossible : des employés appartiennent encore à ce département.");

        _departementRepository.Supprimer(idDepartement);
    }

    private Departement Trouver(int idDepartement) =>
        _departementRepository.ObtenirParId(idDepartement)
        ?? throw new KeyNotFoundException($"Le département {idDepartement} n'existe pas.");

    private static DepartementDto VersDto(Departement d) => new()
    {
        IdDepartement = d.IdDepartement,
        Nom = d.Nom
    };
}