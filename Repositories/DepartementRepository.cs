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

    public IEnumerable<Departement> ObtenirTous() => _store.Departements.ToList();

    public Departement? ObtenirParId(int idDepartement) =>
        _store.Departements.FirstOrDefault(d => d.IdDepartement == idDepartement);

    public bool Existe(int idDepartement) =>
        _store.Departements.Any(d => d.IdDepartement == idDepartement);

    public void Ajouter(Departement departement) => _store.Departements.Add(departement);

    public bool Modifier(int idDepartement, Departement departement)
    {
        var existant = ObtenirParId(idDepartement);
        if (existant == null)
            return false;

        existant.ModifierNom(departement.Nom);
        return true;
    }

    public bool Supprimer(int idDepartement)
    {
        var departement = ObtenirParId(idDepartement);
        return departement != null && _store.Departements.Remove(departement);
    }
}