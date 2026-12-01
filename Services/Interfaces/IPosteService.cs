using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IPosteService
{
    IEnumerable<PosteDto> ObtenirTous();
    PosteDto ObtenirParId(int idPoste);
    PosteDto Creer(PosteDto dto);
    PosteDto Modifier(int idPoste, PosteDto dto);
    void Supprimer(int idPoste);
}