
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Sous-menu de gestion des équipes (CRUD, §7.4).</summary>
public class MenuEquipe
{
    // Mode d'attribution de l'identifiant d'équipe À PRÉCISER par l'équipe (§5.2, §7.4, RG07).
    //  true  : le Gestionnaire saisit l'identifiant (comme pour départements et postes)
    //  false : l'identifiant est généré par l'API (le client envoie 0)
    private const bool IdEquipeSaisiManuellement = true;

    private readonly ApiClient _api;

    public MenuEquipe(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Lister les équipes",
            "Consulter une équipe",
            "Ajouter une équipe",
            "Modifier la description d'une équipe",
            "Supprimer une équipe"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("GESTION DES ÉQUIPES", options);
            int choix = SaisieHelper.LireChoix(options.Length);
            if (choix == 0) return;

            switch (choix)
            {
                case 1: await ListerAsync(); break;
                case 2: await ConsulterAsync(); break;
                case 3: await AjouterAsync(); break;
                case 4: await ModifierAsync(); break;
                case 5: await SupprimerAsync(); break;
            }
            AffichageHelper.Pause();
        }
    }

    private async Task ListerAsync()
    {
        var resultat = await _api.GetEquipesAsync();
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }
        AffichageHelper.AfficherEquipes(resultat.Data ?? new List<EquipeDto>());
    }

    private async Task ConsulterAsync()
    {
        AffichageHelper.Titre("Consultation d'une équipe");
        int id = SaisieHelper.LireIdentifiant("Identifiant de l'équipe");

        var resultat = await _api.GetEquipeAsync(id);
        if (!resultat.Succes || resultat.Data == null)
        {
            AffichageHelper.Erreur(resultat.Succes ? "Équipe introuvable." : resultat.Message);
            return;
        }
        AffichageHelper.AfficherEquipes(new[] { resultat.Data });
    }

    private async Task AjouterAsync()
    {
        AffichageHelper.Titre("Ajout d'une équipe");
        int id = IdEquipeSaisiManuellement ? SaisieHelper.LireIdentifiant("Identifiant de l'équipe") : 0;
        string description = SaisieHelper.LireTexte("Description de l'équipe");

        var resultat = await _api.AjouterEquipeAsync(new EquipeDto { IdEquipe = id, Description = description });
        AffichageHelper.Notifier(resultat, "Équipe ajoutée avec succès.");
    }

    private async Task ModifierAsync()
    {
        AffichageHelper.Titre("Modification d'une équipe");
        int id = SaisieHelper.LireIdentifiant("Identifiant de l'équipe à modifier");

        var existant = await _api.GetEquipeAsync(id);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Équipe introuvable." : existant.Message);
            return;
        }

        AffichageHelper.Info("Appuyez sur Entrée pour conserver la valeur actuelle.");
        string description = SaisieHelper.LireTexte("Description", existant.Data.Description);

        var resultat = await _api.ModifierEquipeAsync(
            id, new EquipeDto { IdEquipe = id, Description = description });
        AffichageHelper.Notifier(resultat, "Équipe modifiée avec succès.");
    }

    private async Task SupprimerAsync()
    {
        AffichageHelper.Titre("Suppression d'une équipe");
        int id = SaisieHelper.LireIdentifiant("Identifiant de l'équipe à supprimer");

        var existant = await _api.GetEquipeAsync(id);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Équipe introuvable." : existant.Message);
            return;
        }

        AffichageHelper.AfficherEquipes(new[] { existant.Data });
        Console.WriteLine();
        if (!SaisieHelper.Confirmer("Confirmer la suppression de cette équipe ?"))
        {
            AffichageHelper.Info("Suppression annulée.");
            return;
        }

        // RG10 : l'API refuse la suppression si des employés sont rattachés ; son message est affiché tel quel.
        var resultat = await _api.SupprimerEquipeAsync(id);
        AffichageHelper.Notifier(resultat, "Équipe supprimée avec succès.");
    }
}