using GestPerso.Data;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;

namespace GestPerso.Repositories;

public class EquipeRepository : IEquipeRepository
{
    private readonly InMemoryDataStore _store;

    public EquipeRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public IEnumerable<Equipe> ObtenirTous() => _store.Equipes.ToList();

    public Equipe? ObtenirParId(int id) => _store.Equipes.FirstOrDefault(e => e.IdEquipe == id);

    public bool Existe(int idEquipe) => _store.Equipes.Any(e => e.IdEquipe == idEquipe);

    public void Ajouter(Equipe equipe) => _store.Equipes.Add(equipe);

    public bool Supprimer(int id)
    {
        var equipe = ObtenirParId(id);
        return equipe is not null && _store.Equipes.Remove(equipe);
    }
}