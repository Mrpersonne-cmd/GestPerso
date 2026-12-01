using GestPerso.Models;

namespace GestPerso.Repositories.Interfaces;

public interface IEquipeRepository
{
    IEnumerable<Equipe> GetAll();
    Equipe? GetById(int id);
    void Add(Equipe equipe);
    bool Delete(int id);
}