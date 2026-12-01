using GestPerso.DTOs;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services;

public class PosteService : IPosteService
{
    private readonly IPosteRepository _posteRepository;
    private readonly IEmployeRepository _employeRepository;

    public PosteService(
        IPosteRepository posteRepository,
        IEmployeRepository employeRepository)
    {
        _posteRepository = posteRepository;
        _employeRepository = employeRepository;
    }

    public IEnumerable<PosteDto> GetAll() =>
        _posteRepository.GetAll().Select(ToDto);

    public PosteDto GetById(int idPoste) =>
        ToDto(Trouver(idPoste));

    public PosteDto Create(PosteDto dto)
    {
        if (dto.IdPoste <= 0)
            throw new ArgumentException("L'identifiant doit être un entier positif.");
        if (string.IsNullOrWhiteSpace(dto.Intitule))
            throw new ArgumentException("L'intitulé ne peut pas être vide.");
        if (_posteRepository.Exists(dto.IdPoste))
            throw new InvalidOperationException("Cet identifiant de poste existe déjà.");

        var poste = new Poste
        {
            IdPoste = dto.IdPoste,
            Intitule = dto.Intitule.Trim()
        };
        _posteRepository.Add(poste);
        return ToDto(poste);
    }

    public PosteDto Update(int idPoste, PosteDto dto)
    {
        var poste = Trouver(idPoste);
        poste.ModifierIntitule(dto.Intitule.Trim());
        _posteRepository.Update(poste);
        return ToDto(poste);
    }

    public void Delete(int idPoste)
    {
        Trouver(idPoste);
        if (_employeRepository.ExisteParPoste(idPoste))
            throw new InvalidOperationException(
                "Suppression impossible : des employés occupent encore ce poste.");
        _posteRepository.Delete(idPoste);
    }

    private Poste Trouver(int idPoste) =>
        _posteRepository.GetById(idPoste)
        ?? throw new KeyNotFoundException($"Le poste {idPoste} n'existe pas.");

    private static PosteDto ToDto(Poste p) => new()
    {
        IdPoste = p.IdPoste,
        Intitule = p.Intitule
    };
}
