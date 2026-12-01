using GestPerso.Models;

namespace GestPerso.Data;

/// <summary>
/// Stockage central en mémoire de GestPerso (aucune base de données).
/// Une SEULE instance est enregistrée en Singleton dans Program.cs :
/// les quatre Repositories reçoivent donc exactement les mêmes listes.
/// </summary>
public class InMemoryDataStore
{
    /// <summary>Employés (utilisé par EmployeRepository).</summary>
    public List<Employe> Employes { get; } = new();

    /// <summary>Départements (utilisé par DepartementRepository).</summary>
    public List<Departement> Departements { get; } = new();

    /// <summary>Postes (utilisé par PosteRepository).</summary>
    public List<Poste> Postes { get; } = new();

    /// <summary>Équipes (utilisé par EquipeRepository).</summary>
    public List<Equipe> Equipes { get; } = new();

    /// <summary>
    /// Verrou à utiliser par les Repositories autour de leurs accès aux listes :
    /// lock (_store.SyncRoot) { ... }
    /// Une API reçoit des requêtes en parallèle, et List&lt;T&gt; n'est pas thread-safe.
    /// </summary>
    public object SyncRoot { get; } = new();
}