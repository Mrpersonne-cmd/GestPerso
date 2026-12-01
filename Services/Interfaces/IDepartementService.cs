using GestPerso.DTOs;

namespace GestPerso.Services.Interfaces;

public interface IDepartementService
{
    IEnumerable<DepartementDto> ObtenirTous();
    DepartementDto ObtenirParId(int idDepartement);
    DepartementDto Creer(DepartementDto dto);
    DepartementDto Modifier(int idDepartement, DepartementDto dto);
    void Supprimer(int idDepartement);
}