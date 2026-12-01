using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IDepartementRepository
{
    IEnumerable<Departement> GetAll();
    Departement? GetById(int idDepartement);
    bool Exists(int idDepartement);
    void Add(Departement departement);
    void Update(Departement departement);
    bool Delete(int idDepartement);
}