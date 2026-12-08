using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IEquipeRepository
{
    IEnumerable<Equipe> ObtenirTous();
    Equipe? ObtenirParId(int id);
    bool Existe(int idEquipe);
    void Ajouter(Equipe equipe);
    bool Supprimer(int id);
}