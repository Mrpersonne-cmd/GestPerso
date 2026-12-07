using GestPerso.Data;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;

namespace GestPerso.Repositories;

public class PosteRepository : IPosteRepository
{
    private readonly InMemoryDataStore _store;

    public PosteRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public IEnumerable<Poste> ObtenirTous() => _store.Postes.ToList();

    public Poste? ObtenirParId(int idPoste) =>
        _store.Postes.FirstOrDefault(p => p.IdPoste == idPoste);

    public bool Existe(int idPoste) =>
        _store.Postes.Any(p => p.IdPoste == idPoste);

    public void Ajouter(Poste poste) => _store.Postes.Add(poste);

    public bool Modifier(int idPoste, Poste poste)
    {
        var existant = ObtenirParId(idPoste);
        if (existant == null)
            return false;

        existant.ModifierIntitule(poste.Intitule);
        return true;
    }

    public bool Supprimer(int idPoste)
    {
        var poste = ObtenirParId(idPoste);
        return poste != null && _store.Postes.Remove(poste);
    }
}