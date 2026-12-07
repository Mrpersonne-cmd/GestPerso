
using System.Net;
using System.Text;
using System.Text.Json;
using GestPerso.DTOs;

namespace GestPerso.Clients;

/// <summary>
/// Résultat d'un appel HTTP vers l'API : succès/échec, message lisible et données éventuelles.
/// </summary>
public sealed class ApiResult<T>
{
    public bool Succes { get; init; }
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
}

/// <summary>
/// Client HTTP unique du Gestionnaire : construit les requêtes, appelle l'API REST locale
/// et désérialise les réponses JSON. Aucune logique d'affichage ici.
/// </summary>
public class ApiClient
{
    private static readonly JsonSerializerOptions OptionsJson = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;

    /// <param name="http">HttpClient dont BaseAddress est définie par Program.cs (Membre 5).</param>
    public ApiClient(HttpClient http)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
    }

    // ------------------------------------------------------------------ Employés

    public Task<ApiResult<List<EmployeDto>>> GetEmployesAsync() =>
        EnvoyerAsync<List<EmployeDto>>(HttpMethod.Get, "api/employes", liste: true);

    public Task<ApiResult<EmployeDto>> GetEmployeAsync(string matricule) =>
        EnvoyerAsync<EmployeDto>(HttpMethod.Get, $"api/employes/{Uri.EscapeDataString(matricule)}");

    public Task<ApiResult<EmployeDto>> AjouterEmployeAsync(EmployeDto employe) =>
        EnvoyerAsync<EmployeDto>(HttpMethod.Post, "api/employes", employe);

    public Task<ApiResult<EmployeDto>> ModifierEmployeAsync(string matricule, EmployeDto employe) =>
        EnvoyerAsync<EmployeDto>(HttpMethod.Put, $"api/employes/{Uri.EscapeDataString(matricule)}", employe);

    public Task<ApiResult<object>> SupprimerEmployeAsync(string matricule) =>
        EnvoyerAsync<object>(HttpMethod.Delete, $"api/employes/{Uri.EscapeDataString(matricule)}");

    // Noms des paramètres de requête : À CONFIRMER avec le Membre 1 (EmployeController).
    public Task<ApiResult<List<EmployeDto>>> RechercherEmployesAsync(string terme) =>
        EnvoyerAsync<List<EmployeDto>>(
            HttpMethod.Get, $"api/employes/recherche?terme={Uri.EscapeDataString(terme)}", liste: true);

    public Task<ApiResult<List<EmployeDto>>> FiltrerEmployesAsync(int? idDepartement, int? idPoste, int? idEquipe)
    {
        var criteres = new List<string>();
        if (idDepartement.HasValue) criteres.Add($"idDepartement={idDepartement.Value}");
        if (idPoste.HasValue) criteres.Add($"idPoste={idPoste.Value}");
        if (idEquipe.HasValue) criteres.Add($"idEquipe={idEquipe.Value}");

        return EnvoyerAsync<List<EmployeDto>>(
            HttpMethod.Get, "api/employes/filtrer?" + string.Join("&", criteres), liste: true);
    }

    /// <param name="critere">nom, prenom, matricule ou dateNaissance</param>
    /// <param name="croissant">true = ordre croissant, false = décroissant</param>
    public Task<ApiResult<List<EmployeDto>>> TrierEmployesAsync(string critere, bool croissant) =>
        EnvoyerAsync<List<EmployeDto>>(
            HttpMethod.Get,
            $"api/employes/trier?critere={Uri.EscapeDataString(critere)}&ordre={(croissant ? "asc" : "desc")}",
            liste: true);

    // ------------------------------------------------------------------ Départements

    public Task<ApiResult<List<DepartementDto>>> GetDepartementsAsync() =>
        EnvoyerAsync<List<DepartementDto>>(HttpMethod.Get, "api/departements", liste: true);

    public Task<ApiResult<DepartementDto>> GetDepartementAsync(int id) =>
        EnvoyerAsync<DepartementDto>(HttpMethod.Get, $"api/departements/{id}");

    public Task<ApiResult<DepartementDto>> AjouterDepartementAsync(DepartementDto departement) =>
        EnvoyerAsync<DepartementDto>(HttpMethod.Post, "api/departements", departement);

    public Task<ApiResult<DepartementDto>> ModifierDepartementAsync(int id, DepartementDto departement) =>
        EnvoyerAsync<DepartementDto>(HttpMethod.Put, $"api/departements/{id}", departement);

    public Task<ApiResult<object>> SupprimerDepartementAsync(int id) =>
        EnvoyerAsync<object>(HttpMethod.Delete, $"api/departements/{id}");

    // ------------------------------------------------------------------ Postes

    public Task<ApiResult<List<PosteDto>>> GetPostesAsync() =>
        EnvoyerAsync<List<PosteDto>>(HttpMethod.Get, "api/postes", liste: true);

    public Task<ApiResult<PosteDto>> GetPosteAsync(int id) =>
        EnvoyerAsync<PosteDto>(HttpMethod.Get, $"api/postes/{id}");

    public Task<ApiResult<PosteDto>> AjouterPosteAsync(PosteDto poste) =>
        EnvoyerAsync<PosteDto>(HttpMethod.Post, "api/postes", poste);

    public Task<ApiResult<PosteDto>> ModifierPosteAsync(int id, PosteDto poste) =>
        EnvoyerAsync<PosteDto>(HttpMethod.Put, $"api/postes/{id}", poste);

    public Task<ApiResult<object>> SupprimerPosteAsync(int id) =>
        EnvoyerAsync<object>(HttpMethod.Delete, $"api/postes/{id}");

    // ------------------------------------------------------------------ Équipes

    public Task<ApiResult<List<EquipeDto>>> GetEquipesAsync() =>
        EnvoyerAsync<List<EquipeDto>>(HttpMethod.Get, "api/equipes", liste: true);

    public Task<ApiResult<EquipeDto>> GetEquipeAsync(int id) =>
        EnvoyerAsync<EquipeDto>(HttpMethod.Get, $"api/equipes/{id}");

    public Task<ApiResult<EquipeDto>> AjouterEquipeAsync(EquipeDto equipe) =>
        EnvoyerAsync<EquipeDto>(HttpMethod.Post, "api/equipes", equipe);

    public Task<ApiResult<EquipeDto>> ModifierEquipeAsync(int id, EquipeDto equipe) =>
        EnvoyerAsync<EquipeDto>(HttpMethod.Put, $"api/equipes/{id}", equipe);

    public Task<ApiResult<object>> SupprimerEquipeAsync(int id) =>
        EnvoyerAsync<object>(HttpMethod.Delete, $"api/equipes/{id}");

    // ------------------------------------------------------------------ Statistiques

    /// <summary>
    /// Retourne le JSON brut des statistiques : la structure exacte de StatistiquesDto (Membre 3)
    /// est affichée de façon générique par AffichageHelper.AfficherStatistiques.
    /// </summary>
    public Task<ApiResult<JsonElement>> GetStatistiquesAsync() =>
        EnvoyerAsync<JsonElement>(HttpMethod.Get, "api/statistiques");

    // ------------------------------------------------------------------ Mécanique HTTP / JSON

    private async Task<ApiResult<T>> EnvoyerAsync<T>(
        HttpMethod methode, string url, object? corps = null, bool liste = false)
    {
        try
        {
            using var requete = new HttpRequestMessage(methode, url);
            if (corps != null)
            {
                string json = JsonSerializer.Serialize(corps, corps.GetType(), OptionsJson);
                requete.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            using var reponse = await _http.SendAsync(requete);
            string brut = await reponse.Content.ReadAsStringAsync();
            return Interpreter<T>(reponse.StatusCode, reponse.IsSuccessStatusCode, brut, liste);
        }
        catch (HttpRequestException)
        {
            return Echec<T>(0, "Impossible de joindre l'API. Vérifiez que le serveur est démarré.");
        }
        catch (TaskCanceledException)
        {
            return Echec<T>(0, "L'API n'a pas répondu dans le délai imparti.");
        }
        catch (JsonException)
        {
            return Echec<T>(0, "Réponse de l'API illisible (format JSON inattendu).");
        }
        catch (InvalidOperationException)
        {
            return Echec<T>(0, "Adresse de l'API non configurée (BaseAddress du HttpClient).");
        }
    }

    private static ApiResult<T> Interpreter<T>(HttpStatusCode code, bool succes, string brut, bool liste)
    {
        JsonElement? racine = null;
        if (!string.IsNullOrWhiteSpace(brut))
        {
            try
            {
                using var doc = JsonDocument.Parse(brut);
                racine = doc.RootElement.Clone();
            }
            catch (JsonException)
            {
                // Corps non JSON : on le traitera comme du texte brut en cas d'erreur.
            }
        }

        string? message = racine.HasValue ? ExtraireMessage(racine.Value) : null;

        if (!succes)
        {
            if (message == null && racine == null && !string.IsNullOrWhiteSpace(brut))
            {
                message = brut.Trim();
                if (message.Length > 200) message = message[..200] + "…";
            }
            return Echec<T>((int)code, message ?? $"Erreur HTTP {(int)code} ({code}).");
        }

        T? donnees = default;
        if (racine.HasValue && typeof(T) != typeof(object))
        {
            JsonElement noeud = racine.Value;

            // Enveloppe { "message": "...", "data": ... } : on extrait "data" si elle existe.
            if (noeud.ValueKind == JsonValueKind.Object && TrouverPropriete(noeud, "data", out var contenu))
                noeud = contenu;

            if (noeud.ValueKind != JsonValueKind.Null && noeud.ValueKind != JsonValueKind.Undefined)
            {
                // Si une liste est attendue mais qu'un seul objet est renvoyé, on l'encapsule.
                string json = liste && noeud.ValueKind == JsonValueKind.Object
                    ? "[" + noeud.GetRawText() + "]"
                    : noeud.GetRawText();
                donnees = JsonSerializer.Deserialize<T>(json, OptionsJson);
            }
        }

        return new ApiResult<T>
        {
            Succes = true,
            StatusCode = (int)code,
            Message = message ?? "Opération réussie.",
            Data = donnees
        };
    }

    private static string? ExtraireMessage(JsonElement racine)
    {
        if (racine.ValueKind != JsonValueKind.Object) return null;

        var parties = new List<string>();

        foreach (var nom in new[] { "message", "error", "erreur", "title", "detail" })
        {
            if (TrouverPropriete(racine, nom, out var valeur)
                && valeur.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(valeur.GetString()))
            {
                parties.Add(valeur.GetString()!);
                break;
            }
        }

        // Format ProblemDetails / validation ASP.NET : "errors": { "champ": ["msg1", "msg2"] }
        if (TrouverPropriete(racine, "errors", out var erreurs))
        {
            if (erreurs.ValueKind == JsonValueKind.Object)
            {
                foreach (var champ in erreurs.EnumerateObject())
                    AjouterTextes(champ.Value, parties);
            }
            else
            {
                AjouterTextes(erreurs, parties);
            }
        }

        return parties.Count > 0 ? string.Join(Environment.NewLine, parties.Distinct()) : null;
    }

    private static void AjouterTextes(JsonElement element, List<string> parties)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            if (!string.IsNullOrWhiteSpace(element.GetString())) parties.Add(element.GetString()!);
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray()) AjouterTextes(item, parties);
        }
    }

    private static bool TrouverPropriete(JsonElement objet, string nom, out JsonElement valeur)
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

    private static ApiResult<T> Echec<T>(int code, string message) =>
        new() { Succes = false, StatusCode = code, Message = message };
}
