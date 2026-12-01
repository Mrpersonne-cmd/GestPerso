using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IEquipeService
{
    IEnumerable<EquipeDto> GetAll();
    EquipeDto GetById(int id);
    EquipeDto Create(EquipeDto dto);
    EquipeDto Update(int id, EquipeDto dto);
    void Delete(int id);
}