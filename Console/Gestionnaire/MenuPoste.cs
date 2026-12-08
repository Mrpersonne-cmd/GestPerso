
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Sous-menu de gestion des postes (CRUD, §7.3). Identifiants saisis manuellement (RG07).</summary>
public class MenuPoste
{
    private readonly ApiClient _api;

    public MenuPoste(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Lister les postes",
            "Consulter un poste",
            "Ajouter un poste",
            "Modifier un poste",
            "Supprimer un poste"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("GESTION DES POSTES", options);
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
        var resultat = await _api.GetPostesAsync();
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }
        AffichageHelper.AfficherPostes(resultat.Data ?? new List<PosteDto>());
    }

    private async Task ConsulterAsync()
    {
        AffichageHelper.Titre("Consultation d'un poste");
        int id = SaisieHelper.LireIdentifiant("Identifiant du poste");

        var resultat = await _api.GetPosteAsync(id);
        if (!resultat.Succes || resultat.Data == null)
        {
            AffichageHelper.Erreur(resultat.Succes ? "Poste introuvable." : resultat.Message);
            return;
        }
        AffichageHelper.AfficherPostes(new[] { resultat.Data });
    }

    private async Task AjouterAsync()
    {
        AffichageHelper.Titre("Ajout d'un poste");
        int id = SaisieHelper.LireIdentifiant("Identifiant du poste");
        string intitule = SaisieHelper.LireTexte("Intitulé du poste");

        var resultat = await _api.AjouterPosteAsync(new PosteDto { IdPoste = id, Intitule = intitule });
        AffichageHelper.Notifier(resultat, "Poste ajouté avec succès.");
    }

    private async Task ModifierAsync()
    {
        AffichageHelper.Titre("Modification d'un poste");
        int ancienId = SaisieHelper.LireIdentifiant("Identifiant du poste à modifier");

        var existant = await _api.GetPosteAsync(ancienId);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Poste introuvable." : existant.Message);
            return;
        }

        AffichageHelper.Info("Appuyez sur Entrée pour conserver la valeur actuelle.");
        int nouvelId = SaisieHelper.LireIdentifiant("Identifiant", existant.Data.IdPoste);
        string intitule = SaisieHelper.LireTexte("Intitulé", existant.Data.Intitule);

        var resultat = await _api.ModifierPosteAsync(
            ancienId, new PosteDto { IdPoste = nouvelId, Intitule = intitule });
        AffichageHelper.Notifier(resultat, "Poste modifié avec succès.");
    }

    private async Task SupprimerAsync()
    {
        AffichageHelper.Titre("Suppression d'un poste");
        int id = SaisieHelper.LireIdentifiant("Identifiant du poste à supprimer");

        var existant = await _api.GetPosteAsync(id);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Poste introuvable." : existant.Message);
            return;
        }

        AffichageHelper.AfficherPostes(new[] { existant.Data });
        Console.WriteLine();
        if (!SaisieHelper.Confirmer("Confirmer la suppression de ce poste ?"))
        {
            AffichageHelper.Info("Suppression annulée.");
            return;
        }

        // RG09 : l'API refuse la suppression si le poste est occupé ; son message est affiché tel quel.
        var resultat = await _api.SupprimerPosteAsync(id);
        AffichageHelper.Notifier(resultat, "Poste supprimé avec succès.");
    }
}