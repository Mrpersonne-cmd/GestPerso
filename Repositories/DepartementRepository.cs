using GestPerso.Data;
using GestPerso.Models;
using GestPerso.Repositories.Interfaces;

namespace GestPerso.Repositories;

public class DepartementRepository : IDepartementRepository
{
    private readonly InMemoryDataStore _store;

    public DepartementRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public IEnumerable<Departement> GetAll() => _store.Departements.ToList();

    public Departement? GetById(int idDepartement) =>
        _store.Departements.FirstOrDefault(d => d.IdDepartement == idDepartement);

    public bool Exists(int idDepartement) =>
        _store.Departements.Any(d => d.IdDepartement == idDepartement);

    public void Add(Departement departement) => _store.Departements.Add(departement);

    public void Update(Departement departement)
    {
        var existant = GetById(departement.IdDepartement);
        existant?.ModifierNom(departement.Nom);
    }

    public bool Delete(int idDepartement)
    {
        var departement = GetById(idDepartement);
        return departement != null && _store.Departements.Remove(departement);
    }
}