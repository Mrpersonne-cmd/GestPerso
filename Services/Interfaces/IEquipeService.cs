using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IEquipeService
{
    IEnumerable<EquipeDto> ObtenirTous();
    EquipeDto ObtenirParId(int id);
    EquipeDto Ajouter(EquipeDto dto);
    EquipeDto Modifier(int id, EquipeDto dto);
    void Supprimer(int id);
}