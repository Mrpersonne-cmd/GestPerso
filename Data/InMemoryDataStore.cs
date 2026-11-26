using GestPerso.Models;
namespace GestPerso.Data;
public class InMemoryDataStore
{
    public List<Employe> Employes { get; }= new();
    public List<Departement> Departements { get; }= new();
    public List<Equipe> Equipes { get; }= new();
    public List<Poste> Postes { get; }= new();
}