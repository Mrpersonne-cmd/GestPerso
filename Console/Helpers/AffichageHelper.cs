using System.Text.Json;
using System.Text.RegularExpressions;
using GestPerso.Clients;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Helpers;

public enum FiltreStatistiques
{
    Totaux,
    Repartitions,
    Tout
}

/// <summary>
/// Départements, postes et équipes existants, récupérés via l'API pour proposer des choix
/// à l'utilisateur et afficher des noms plutôt que des identifiants.
/// </summary>
public sealed class Referentiel
{
    public List<DepartementDto> Departements { get; init; } = new();
    public List<PosteDto> Postes { get; init; } = new();
    public List<EquipeDto> Equipes { get; init; } = new();

    public IReadOnlyCollection<(int Id, string Libelle)> ChoixDepartements =>
        Departements.Select(d => (d.IdDepartement, d.Nom)).ToList();

    public IReadOnlyCollection<(int Id, string Libelle)> ChoixPostes =>
        Postes.Select(p => (p.IdPoste, p.Intitule)).ToList();

    public IReadOnlyCollection<(int Id, string Libelle)> ChoixEquipes =>
        Equipes.Select(e => (e.IdEquipe, e.Description)).ToList();

    public string NomDepartement(int id) =>
        Departements.FirstOrDefault(d => d.IdDepartement == id)?.Nom ?? $"#{id}";

    public string NomPoste(int id) =>
        Postes.FirstOrDefault(p => p.IdPoste == id)?.Intitule ?? $"#{id}";

    public string NomEquipe(int? id) =>
        id == null ? "—" : Equipes.FirstOrDefault(e => e.IdEquipe == id)?.Description ?? $"#{id}";

    /// <summary>Charge les trois listes ; affiche l'erreur et retourne null en cas d'échec.</summary>
    public static async Task<Referentiel?> ChargerAsync(ApiClient api)
    {
        var departements = await api.GetDepartementsAsync();
        if (!departements.Succes) { AffichageHelper.Erreur(departements.Message); return null; }

        var postes = await api.GetPostesAsync();
        if (!postes.Succes) { AffichageHelper.Erreur(postes.Message); return null; }

        var equipes = await api.GetEquipesAsync();
        if (!equipes.Succes) { AffichageHelper.Erreur(equipes.Message); return null; }

        return new Referentiel
        {
            Departements = departements.Data ?? new List<DepartementDto>(),
            Postes = postes.Data ?? new List<PosteDto>(),
            Equipes = equipes.Data ?? new List<EquipeDto>()
        };
    }
}

/// <summary>Affichage console : titres, menus, messages colorés, tableaux et statistiques.</summary>
public static class AffichageHelper
{
    // ------------------------------------------------------------ Messages

    public static void Titre(string titre)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {titre} =====");
    }

    public static void Succes(string message) => Ecrire("✔ " + message, ConsoleColor.Green);
    public static void Erreur(string message) => Ecrire("✘ " + message, ConsoleColor.Red);
    public static void Info(string message) => Ecrire(message, ConsoleColor.Cyan);

    /// <summary>Affiche le message de l'API (succès ou erreur) et retourne true si succès.</summary>
    public static bool Notifier<T>(ApiResult<T> resultat, string messageSucces)
    {
        if (resultat.Succes)
        {
            bool genere = resultat.Message == "Opération réussie.";
            Succes(genere ? messageSucces : resultat.Message);
        }
        else
        {
            Erreur(resultat.Message);
        }
        return resultat.Succes;
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Appuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }

    public static void AfficherMenu(string titre, IReadOnlyList<string> options, string libelleZero = "Retour")
    {
        Titre(titre);
        for (int i = 0; i < options.Count; i++)
            Console.WriteLine($"  {i + 1}. {options[i]}");
        Console.WriteLine($"  0. {libelleZero}");
        Console.WriteLine();
    }

    // ------------------------------------------------------------ Employés

    public static void AfficherEmployes(IReadOnlyCollection<EmployeDto> employes, Referentiel? refs = null)
    {
        if (employes.Count == 0)
        {
            Info("Aucun employé à afficher.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine(
            $"{Cellule("Matricule", 10)} {Cellule("Nom", 16)} {Cellule("Prénom", 16)} {Cellule("Naissance", 10)} " +
            $"{Cellule("Département", 16)} {Cellule("Poste", 16)} {Cellule("Équipe", 16)}");
        Console.WriteLine(new string('-', 106));

        foreach (var e in employes)
        {
            string departement = refs?.NomDepartement(e.IdDepartement) ?? e.IdDepartement.ToString();
            string poste = refs?.NomPoste(e.IdPoste) ?? e.IdPoste.ToString();
            string equipe = refs != null ? refs.NomEquipe(e.IdEquipe) : e.IdEquipe?.ToString() ?? "—";

            Console.WriteLine(
                $"{Cellule(e.Matricule, 10)} {Cellule(e.Nom, 16)} {Cellule(e.Prenom, 16)} " +
                $"{Cellule(e.DateNaissance.ToString("yyyy-MM-dd"), 10)} " +
                $"{Cellule(departement, 16)} {Cellule(poste, 16)} {Cellule(equipe, 16)}");
        }

        Info($"{employes.Count} employé(s).");
    }

    public static void AfficherDetailEmploye(EmployeDto e, Referentiel? refs = null)
    {
        Console.WriteLine();
        Console.WriteLine($"  Matricule      : {e.Matricule}");
        Console.WriteLine($"  Nom            : {e.Nom}");
        Console.WriteLine($"  Prénom         : {e.Prenom}");
        Console.WriteLine($"  Date naissance : {e.DateNaissance:yyyy-MM-dd}");
        Console.WriteLine($"  Adresse        : {ValeurOuTiret(e.Adresse)}");
        Console.WriteLine($"  Téléphone      : {ValeurOuTiret(e.Telephone)}");
        Console.WriteLine($"  E-mail         : {ValeurOuTiret(e.Email)}");
        Console.WriteLine($"  Département    : {refs?.NomDepartement(e.IdDepartement) ?? e.IdDepartement.ToString()} (id {e.IdDepartement})");
        Console.WriteLine($"  Poste          : {refs?.NomPoste(e.IdPoste) ?? e.IdPoste.ToString()} (id {e.IdPoste})");
        Console.WriteLine($"  Équipe         : {(refs != null ? refs.NomEquipe(e.IdEquipe) : e.IdEquipe?.ToString() ?? "—")}"
                          + (e.IdEquipe.HasValue ? $" (id {e.IdEquipe})" : string.Empty));
    }

    // ------------------------------------------------------------ Départements, postes, équipes

    public static void AfficherDepartements(IReadOnlyCollection<DepartementDto> departements) =>
        AfficherTableauSimple("Id", "Nom", departements.Select(d => (d.IdDepartement, d.Nom)), "département(s)");

    public static void AfficherPostes(IReadOnlyCollection<PosteDto> postes) =>
        AfficherTableauSimple("Id", "Intitulé", postes.Select(p => (p.IdPoste, p.Intitule)), "poste(s)");

    public static void AfficherEquipes(IReadOnlyCollection<EquipeDto> equipes) =>
        AfficherTableauSimple("Id", "Description", equipes.Select(e => (e.IdEquipe, e.Description)), "équipe(s)");

    private static void AfficherTableauSimple(
        string colId, string colLibelle, IEnumerable<(int Id, string Libelle)> lignes, string unite)
    {
        var liste = lignes.ToList();
        if (liste.Count == 0)
        {
            Info($"Aucun élément à afficher ({unite}).");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{Cellule(colId, 6)} {colLibelle}");
        Console.WriteLine(new string('-', 60));
        foreach (var ligne in liste)
            Console.WriteLine($"{Cellule(ligne.Id.ToString(), 6)} {ligne.Libelle}");
        Info($"{liste.Count} {unite}.");
    }

    // ------------------------------------------------------------ Statistiques (JSON générique)

    public static void AfficherStatistiques(JsonElement racine, FiltreStatistiques filtre)
    {
        if (racine.ValueKind != JsonValueKind.Object)
        {
            Console.WriteLine($"  {racine}");
            return;
        }

        Console.WriteLine();
        foreach (var propriete in racine.EnumerateObject())
        {
            bool scalaire = propriete.Value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array);
            if (filtre == FiltreStatistiques.Totaux && !scalaire) continue;
            if (filtre == FiltreStatistiques.Repartitions && scalaire) continue;
            AfficherNoeud(Libelle(propriete.Name), propriete.Value, 0);
        }
    }

    private static void AfficherNoeud(string nom, JsonElement valeur, int niveau)
    {
        string marge = new string(' ', 2 + niveau * 3);

        switch (valeur.ValueKind)
        {
            case JsonValueKind.Object:
                Console.WriteLine($"{marge}{nom} :");
                foreach (var enfant in valeur.EnumerateObject())
                    AfficherNoeud(enfant.Name, enfant.Value, niveau + 1);
                break;

            case JsonValueKind.Array:
                Console.WriteLine($"{marge}{nom} :");
                foreach (var element in valeur.EnumerateArray())
                {
                    if (element.ValueKind == JsonValueKind.Object
                        && TrouverChamp(element, "libelle", out var libelle)
                        && TrouverChamp(element, "nombreEmployes", out var nombre))
                    {
                        // Répartition { id, libelle, nombreEmployes } : « Informatique : 5 employé(s) »
                        Console.WriteLine($"{marge}   - {Texte(libelle)} : {Texte(nombre)} employé(s)");
                    }
                    else if (element.ValueKind == JsonValueKind.Object)
                    {
                        string ligne = string.Join(" | ",
                            element.EnumerateObject().Select(p => $"{Libelle(p.Name)} : {Texte(p.Value)}"));
                        Console.WriteLine($"{marge}   - {ligne}");
                    }
                    else
                    {
                        Console.WriteLine($"{marge}   - {Texte(element)}");
                    }
                }
                break;

            default:
                Console.WriteLine($"{marge}{nom} : {Texte(valeur)}");
                break;
        }
    }

    private static string Texte(JsonElement valeur) => valeur.ValueKind switch
    {
        JsonValueKind.String => valeur.GetString() ?? string.Empty,
        JsonValueKind.Null => "—",
        _ => valeur.GetRawText()
    };

    private static string ValeurOuTiret(string? valeur) =>
        string.IsNullOrWhiteSpace(valeur) ? "—" : valeur;

    private static bool TrouverChamp(JsonElement objet, string nom, out JsonElement valeur)
    {
        foreach (var propriete in objet.EnumerateObject())
        {
            if (string.Equals(propriete.Name, nom, StringComparison.OrdinalIgnoreCase))
            {
                valeur = propriete.Value;
                return true;
            }
        }
        valeur = default;
        return false;
    }

    private static readonly Dictionary<string, string> LibellesStatistiques = new(StringComparer.OrdinalIgnoreCase)
    {
        ["totalEmployes"] = "Nombre total d'employés",
        ["totalDepartements"] = "Nombre total de départements",
        ["totalPostes"] = "Nombre total de postes",
        ["totalEquipes"] = "Nombre total d'équipes",
        ["employesSansEquipe"] = "Employés sans équipe",
        ["employesParDepartement"] = "Employés par département",
        ["employesParPoste"] = "Employés par poste",
        ["employesParEquipe"] = "Employés par équipe"
    };

    /// <summary>"totalEmployes" → "Nombre total d'employés" ; autres noms : "nombreXyz" → "Nombre Xyz".</summary>
    private static string Libelle(string nomPropriete)
    {
        if (string.IsNullOrEmpty(nomPropriete)) return nomPropriete;
        if (LibellesStatistiques.TryGetValue(nomPropriete, out var connu)) return connu;
        string espace = Regex.Replace(nomPropriete, "([a-z0-9])([A-Z])", "$1 $2");
        return char.ToUpperInvariant(espace[0]) + espace[1..];
    }

    // ------------------------------------------------------------ Utilitaires

    private static string Cellule(string? texte, int largeur)
    {
        texte ??= string.Empty;
        if (texte.Length > largeur) texte = texte[..(largeur - 1)] + "…";
        return texte.PadRight(largeur);
    }

    private static void Ecrire(string message, ConsoleColor couleur)
    {
        var ancienne = Console.ForegroundColor;
        Console.ForegroundColor = couleur;
        Console.WriteLine(message);
        Console.ForegroundColor = ancienne;
    }
}