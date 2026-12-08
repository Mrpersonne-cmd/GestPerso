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

    public IEnumerable<PosteDto> ObtenirTous() =>
        _posteRepository.ObtenirTous().Select(VersDto);

    public PosteDto ObtenirParId(int idPoste) =>
        VersDto(Trouver(idPoste));

    public PosteDto Creer(PosteDto dto)
    {
        if (dto.IdPoste <= 0)
            throw new ArgumentException("L'identifiant doit être un entier positif.");
        if (string.IsNullOrWhiteSpace(dto.Intitule))
            throw new ArgumentException("L'intitulé ne peut pas être vide.");
        if (_posteRepository.Existe(dto.IdPoste))
            throw new InvalidOperationException("Cet identifiant de poste existe déjà.");

        var poste = new Poste
        {
            IdPoste = dto.IdPoste,
            Intitule = dto.Intitule.Trim()
        };
        _posteRepository.Ajouter(poste);
        return VersDto(poste);
    }

    public PosteDto Modifier(int idPoste, PosteDto dto)
    {
        Trouver(idPoste);
        if (string.IsNullOrWhiteSpace(dto.Intitule))
            throw new ArgumentException("L'intitulé ne peut pas être vide.");

        _posteRepository.Modifier(
            idPoste,
            new Poste { IdPoste = idPoste, Intitule = dto.Intitule.Trim() });

        return ObtenirParId(idPoste);
    }

    public void Supprimer(int idPoste)
    {
        Trouver(idPoste);

        if (_employeRepository.ObtenirTous().Any(e => e.IdPoste == idPoste))
            throw new InvalidOperationException(
                "Suppression impossible : des employés occupent encore ce poste.");

        _posteRepository.Supprimer(idPoste);
    }

    private Poste Trouver(int idPoste) =>
        _posteRepository.ObtenirParId(idPoste)
        ?? throw new KeyNotFoundException($"Le poste {idPoste} n'existe pas.");

    private static PosteDto VersDto(Poste p) => new()
    {
        IdPoste = p.IdPoste,
        Intitule = p.Intitule
    };
}