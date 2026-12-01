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

    public IEnumerable<Poste> GetAll() => _store.Postes.ToList();

    public Poste? GetById(int idPoste) =>
        _store.Postes.FirstOrDefault(p => p.IdPoste == idPoste);

    public bool Exists(int idPoste) =>
        _store.Postes.Any(p => p.IdPoste == idPoste);

    public void Add(Poste poste) => _store.Postes.Add(poste);

    public void Update(Poste poste)
    {
        var existant = GetById(poste.IdPoste);
        existant?.ModifierIntitule(poste.Intitule);
    }

    public bool Delete(int idPoste)
    {
        var poste = GetById(idPoste);
        return poste != null && _store.Postes.Remove(poste);
    }
}