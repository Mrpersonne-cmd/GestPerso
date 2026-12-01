using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IDepartementService
{
    IEnumerable<DepartementDto> GetAll();
    DepartementDto GetById(int idDepartement);
    DepartementDto Create(DepartementDto dto);
    DepartementDto Update(int idDepartement, DepartementDto dto);
    void Delete(int idDepartement);
}