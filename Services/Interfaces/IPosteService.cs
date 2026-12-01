using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IPosteRepository
{
    IEnumerable<Poste> GetAll();
    Poste? GetById(int idPoste);
    bool Exists(int idPoste);
    void Add(Poste poste);
    void Update(Poste poste);
    bool Delete(int idPoste);
}