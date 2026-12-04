namespace GestPerso.DTOs;

public class StatistiquesDto
{
    public int TotalEmployes { get; set; }
    public int TotalDepartements { get; set; }
    public int TotalPostes { get; set; }
    public int TotalEquipes { get; set; }
    public int EmployesSansEquipe { get; set; }
    public List<RepartitionDto> EmployesParDepartement { get; set; } = new();
    public List<RepartitionDto> EmployesParPoste { get; set; } = new();
    public List<RepartitionDto> EmployesParEquipe { get; set; } = new();
}

public class RepartitionDto
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int NombreEmployes { get; set; }
}