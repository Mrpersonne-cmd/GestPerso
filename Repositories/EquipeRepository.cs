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

    public IEnumerable<Equipe> GetAll() => _store.Equipes.ToList();

    public Equipe? GetById(int id) => _store.Equipes.FirstOrDefault(e => e.IdEquipe == id);

    public void Add(Equipe equipe) => _store.Equipes.Add(equipe);

    public bool Delete(int id)
    {
        var equipe = GetById(id);
        return equipe is not null && _store.Equipes.Remove(equipe);
    }
}