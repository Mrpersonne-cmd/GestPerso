using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IDepartementRepository
{
    IEnumerable<Departement> ObtenirTous();
    Departement? ObtenirParId(int idDepartement);
    bool Existe(int idDepartement);
    void Ajouter(Departement departement);
    bool Modifier(int idDepartement, Departement departement);
    bool Supprimer(int idDepartement);
}