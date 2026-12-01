using GestPerso.DTOs;
using GestPerso.Repositories.Interfaces;
using GestPerso.Services.Interfaces;

namespace GestPerso.Services;

// Les statistiques sont calculées à partir des repositories existants
// (pas de StatistiquesRepository).
public class StatistiquesService : IStatistiquesService
{
    private readonly IEmployeRepository _employeRepository;
    private readonly IDepartementRepository _departementRepository;
    private readonly IPosteRepository _posteRepository;
    private readonly IEquipeRepository _equipeRepository;

    public StatistiquesService(
        IEmployeRepository employeRepository,
        IDepartementRepository departementRepository,
        IPosteRepository posteRepository,
        IEquipeRepository equipeRepository)
    {
        _employeRepository = employeRepository;
        _departementRepository = departementRepository;
        _posteRepository = posteRepository;
        _equipeRepository = equipeRepository;
    }

    public StatistiquesDto Calculer()
    {
        var employes = _employeRepository.ObtenirTous().ToList();
        var departements = _departementRepository.ObtenirTous().ToList();
        var postes = _posteRepository.ObtenirTous().ToList();
        var equipes = _equipeRepository.ObtenirTous().ToList();

        return new StatistiquesDto
        {
            TotalEmployes = employes.Count,
            TotalDepartements = departements.Count,
            TotalPostes = postes.Count,
            TotalEquipes = equipes.Count,

            // Employés dont le rattachement à une équipe est facultatif (IdEquipe null).
            EmployesSansEquipe = employes.Count(e => e.IdEquipe is null),

            // Chaque département, poste et équipe apparaît, même avec 0 employé.
            EmployesParDepartement = departements
                .Select(d => new RepartitionDto
                {
                    Id = d.IdDepartement,
                    Libelle = d.Nom,
                    NombreEmployes = employes.Count(e => e.IdDepartement == d.IdDepartement)
                })
                .ToList(),

            EmployesParPoste = postes
                .Select(p => new RepartitionDto
                {
                    Id = p.IdPoste,
                    Libelle = p.Intitule,
                    NombreEmployes = employes.Count(e => e.IdPoste == p.IdPoste)
                })
                .ToList(),

            EmployesParEquipe = equipes
                .Select(q => new RepartitionDto
                {
                    Id = q.IdEquipe,
                    Libelle = q.Description,
                    NombreEmployes = employes.Count(e => e.IdEquipe == q.IdEquipe)
                })
                .ToList()
        };
    }
}