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

    public IEnumerable<DepartementDto> GetAll() =>
        _departementRepository.GetAll().Select(ToDto);

    public DepartementDto GetById(int idDepartement) =>
        ToDto(Trouver(idDepartement));

    public DepartementDto Create(DepartementDto dto)
    {
        if (dto.IdDepartement <= 0)
            throw new ArgumentException("L'identifiant doit être un entier positif.");
        if (string.IsNullOrWhiteSpace(dto.Nom))
            throw new ArgumentException("Le nom ne peut pas être vide.");
        if (_departementRepository.Exists(dto.IdDepartement))
            throw new InvalidOperationException("Cet identifiant de département existe déjà.");

        var departement = new Departement
        {
            IdDepartement = dto.IdDepartement,
            Nom = dto.Nom.Trim()
        };
        _departementRepository.Add(departement);
        return ToDto(departement);
    }

    public DepartementDto Update(int idDepartement, DepartementDto dto)
    {
        var departement = Trouver(idDepartement);
        departement.ModifierNom(dto.Nom.Trim());
        _departementRepository.Update(departement);
        return ToDto(departement);
    }

    public void Delete(int idDepartement)
    {
        Trouver(idDepartement);
        if (_employeRepository.ExisteParDepartement(idDepartement))
            throw new InvalidOperationException(
                "Suppression impossible : des employés appartiennent encore à ce département.");
        _departementRepository.Delete(idDepartement);
    }

    private Departement Trouver(int idDepartement) =>
        _departementRepository.GetById(idDepartement)
        ?? throw new KeyNotFoundException($"Le département {idDepartement} n'existe pas.");

    private static DepartementDto ToDto(Departement d) => new()
    {
        IdDepartement = d.IdDepartement,
        Nom = d.Nom
    };
}