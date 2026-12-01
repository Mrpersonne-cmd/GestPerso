using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IPosteService
{
    IEnumerable<PosteDto> GetAll();
    PosteDto GetById(int idPoste);
    PosteDto Create(PosteDto dto);
    PosteDto Update(int idPoste, PosteDto dto);
    void Delete(int idPoste);
}