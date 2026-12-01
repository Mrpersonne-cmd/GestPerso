
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Sous-menu de gestion des départements (CRUD, §7.2). Identifiants saisis manuellement (RG07).</summary>
public class MenuDepartement
{
    private readonly ApiClient _api;

    public MenuDepartement(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Lister les départements",
            "Consulter un département",
            "Ajouter un département",
            "Modifier un département",
            "Supprimer un département"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("GESTION DES DÉPARTEMENTS", options);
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
        var resultat = await _api.GetDepartementsAsync();
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }
        AffichageHelper.AfficherDepartements(resultat.Data ?? new List<DepartementDto>());
    }

    private async Task ConsulterAsync()
    {
        AffichageHelper.Titre("Consultation d'un département");
        int id = SaisieHelper.LireIdentifiant("Identifiant du département");

        var resultat = await _api.GetDepartementAsync(id);
        if (!resultat.Succes || resultat.Data == null)
        {
            AffichageHelper.Erreur(resultat.Succes ? "Département introuvable." : resultat.Message);
            return;
        }
        AffichageHelper.AfficherDepartements(new[] { resultat.Data });
    }

    private async Task AjouterAsync()
    {
        AffichageHelper.Titre("Ajout d'un département");
        int id = SaisieHelper.LireIdentifiant("Identifiant du département");
        string nom = SaisieHelper.LireTexte("Nom du département");

        var resultat = await _api.AjouterDepartementAsync(new DepartementDto { IdDepartement = id, Nom = nom });
        AffichageHelper.Notifier(resultat, "Département ajouté avec succès.");
    }

    private async Task ModifierAsync()
    {
        AffichageHelper.Titre("Modification d'un département");
        int ancienId = SaisieHelper.LireIdentifiant("Identifiant du département à modifier");

        var existant = await _api.GetDepartementAsync(ancienId);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Département introuvable." : existant.Message);
            return;
        }

        AffichageHelper.Info("Appuyez sur Entrée pour conserver la valeur actuelle.");
        int nouvelId = SaisieHelper.LireIdentifiant("Identifiant", existant.Data.IdDepartement);
        string nom = SaisieHelper.LireTexte("Nom", existant.Data.Nom);

        var resultat = await _api.ModifierDepartementAsync(
            ancienId, new DepartementDto { IdDepartement = nouvelId, Nom = nom });
        AffichageHelper.Notifier(resultat, "Département modifié avec succès.");
    }

    private async Task SupprimerAsync()
    {
        AffichageHelper.Titre("Suppression d'un département");
        int id = SaisieHelper.LireIdentifiant("Identifiant du département à supprimer");

        var existant = await _api.GetDepartementAsync(id);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Département introuvable." : existant.Message);
            return;
        }

        AffichageHelper.AfficherDepartements(new[] { existant.Data });
        Console.WriteLine();
        if (!SaisieHelper.Confirmer("Confirmer la suppression de ce département ?"))
        {
            AffichageHelper.Info("Suppression annulée.");
            return;
        }

        // RG08 : l'API refuse la suppression si des employés sont rattachés ; son message est affiché tel quel.
        var resultat = await _api.SupprimerDepartementAsync(id);
        AffichageHelper.Notifier(resultat, "Département supprimé avec succès.");
    }
}