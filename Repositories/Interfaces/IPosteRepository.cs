using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IPosteRepository
{
    IEnumerable<Poste> ObtenirTous();
    Poste? ObtenirParId(int idPoste);
    bool Existe(int idPoste);
    void Ajouter(Poste poste);
    bool Modifier(int idPoste, Poste poste);
    bool Supprimer(int idPoste);
}