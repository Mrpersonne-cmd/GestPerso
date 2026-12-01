
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Consultation des statistiques (§7.6) via GET /api/statistiques.</summary>
public class MenuStatistiques
{
    private readonly ApiClient _api;

    public MenuStatistiques(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Totaux (employés, départements, postes, équipes)",
            "Répartitions (par département, poste et équipe)",
            "Toutes les statistiques"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("STATISTIQUES", options);
            int choix = SaisieHelper.LireChoix(options.Length);
            if (choix == 0) return;

            var filtre = choix switch
            {
                1 => FiltreStatistiques.Totaux,
                2 => FiltreStatistiques.Repartitions,
                _ => FiltreStatistiques.Tout
            };

            await AfficherAsync(filtre);
            AffichageHelper.Pause();
        }
    }

    private async Task AfficherAsync(FiltreStatistiques filtre)
    {
        var resultat = await _api.GetStatistiquesAsync();
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }

        if (resultat.Data.ValueKind == System.Text.Json.JsonValueKind.Undefined)
        {
            AffichageHelper.Info("Aucune statistique disponible.");
            return;
        }

        AffichageHelper.Titre("Statistiques");
        AffichageHelper.AfficherStatistiques(resultat.Data, filtre);
    }
}