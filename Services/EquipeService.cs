using GestPerso.DTOs;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services;

// Erreurs signalées par des exceptions, converties en codes HTTP par le contrôleur :
//   ArgumentException          -> 400 (données invalides)
//   KeyNotFoundException       -> 404 (équipe introuvable)
//   InvalidOperationException  -> 409 (doublon ou suppression refusée)
public class EquipeService : IEquipeService
{
    private readonly IEquipeRepository _equipeRepository;
    private readonly IEmployeRepository _employeRepository;

    public EquipeService(IEquipeRepository equipeRepository, IEmployeRepository employeRepository)
    {
        _equipeRepository = equipeRepository;
        _employeRepository = employeRepository;
    }

    public IEnumerable<EquipeDto> ObtenirTous() =>
        _equipeRepository.ObtenirTous().Select(ToDto).ToList();

    public EquipeDto ObtenirParId(int id) => ToDto(Trouver(id));

    public EquipeDto Ajouter(EquipeDto dto)
    {
        if (dto.IdEquipe <= 0)
            throw new ArgumentException("L'identifiant de l'équipe doit être un entier positif.");
        ValiderDescription(dto.Description);

        if (_equipeRepository.ObtenirParId(dto.IdEquipe) is not null)
            throw new InvalidOperationException($"Une équipe avec l'identifiant {dto.IdEquipe} existe déjà.");

        var equipe = new Equipe { IdEquipe = dto.IdEquipe, Description = dto.Description.Trim() };
        _equipeRepository.Ajouter(equipe);
        return ToDto(equipe);
    }

    public EquipeDto Modifier(int id, EquipeDto dto)
    {
        ValiderDescription(dto.Description);
        var equipe = Trouver(id);
        equipe.ModifierDescription(dto.Description);
        return ToDto(equipe);
    }

    public void Supprimer(int id)
    {
        Trouver(id);

        // RG10 : une équipe rattachée à au moins un employé ne peut pas être supprimée.
        if (_employeRepository.ObtenirTous().Any(e => e.IdEquipe == id))
            throw new InvalidOperationException(
                "Suppression impossible : des employés sont rattachés à cette équipe. Réaffectez-les d'abord.");

        _equipeRepository.Supprimer(id);
    }

    private Equipe Trouver(int id) =>
        _equipeRepository.ObtenirParId(id)
        ?? throw new KeyNotFoundException($"Aucune équipe avec l'identifiant {id}.");

    private static void ValiderDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("La description de l'équipe est obligatoire.");
    }

    private static EquipeDto ToDto(Equipe e) =>
        new() { IdEquipe = e.IdEquipe, Description = e.Description };
}