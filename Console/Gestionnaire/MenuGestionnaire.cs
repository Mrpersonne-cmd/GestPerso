
using System.Text;
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>
/// Menu principal du Gestionnaire : unique interface utilisateur de GestPerso.
/// Appelé par Program.cs (Membre 5) une fois l'API démarrée.
/// </summary>
public class MenuGestionnaire
{
    private readonly MenuEmploye _menuEmploye;
    private readonly MenuDepartement _menuDepartement;
    private readonly MenuPoste _menuPoste;
    private readonly MenuEquipe _menuEquipe;
    private readonly MenuRecherche _menuRecherche;
    private readonly MenuStatistiques _menuStatistiques;

    public MenuGestionnaire(ApiClient api)
    {
        _menuEmploye = new MenuEmploye(api);
        _menuDepartement = new MenuDepartement(api);
        _menuPoste = new MenuPoste(api);
        _menuEquipe = new MenuEquipe(api);
        _menuRecherche = new MenuRecherche(api);
        _menuStatistiques = new MenuStatistiques(api);
    }

    /// <summary>Boucle du menu principal ; se termine quand le Gestionnaire choisit « Quitter ».</summary>
    public async Task ExecuterAsync()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8; // accents et symboles
        }
        catch (IOException)
        {
            // Console indisponible ou redirigée : on continue avec l'encodage par défaut.
        }

        var options = new[]
        {
            "Gérer les employés",
            "Gérer les départements",
            "Gérer les postes",
            "Gérer les équipes",
            "Rechercher, filtrer, trier les employés",
            "Consulter les statistiques"
        };

        while (true)
        {
            try
            {
                AffichageHelper.AfficherMenu("GESTPERSO — MENU DU GESTIONNAIRE", options, "Quitter");
                int choix = SaisieHelper.LireChoix(options.Length);

                if (choix == 0)
                {
                    AffichageHelper.Info("Fermeture de GestPerso. Au revoir !");
                    return;
                }

                switch (choix)
                {
                    case 1: await _menuEmploye.ExecuterAsync(); break;
                    case 2: await _menuDepartement.ExecuterAsync(); break;
                    case 3: await _menuPoste.ExecuterAsync(); break;
                    case 4: await _menuEquipe.ExecuterAsync(); break;
                    case 5: await _menuRecherche.ExecuterAsync(); break;
                    case 6: await _menuStatistiques.ExecuterAsync(); break;
                }
            }
            catch (EndOfStreamException)
            {
                return; // entrée console fermée (Ctrl+Z / Ctrl+D)
            }
            catch (Exception ex)
            {
                // Évite l'arrêt brutal : on signale l'erreur et on revient au menu principal.
                AffichageHelper.Erreur($"Une erreur inattendue est survenue : {ex.Message}");
                AffichageHelper.Pause();
            }
        }
    }
}