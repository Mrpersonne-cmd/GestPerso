
using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Recherche, filtrage et tri des employés (§7.5).</summary>
public class MenuRecherche
{
    private readonly ApiClient _api;

    public MenuRecherche(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Rechercher un employé (matricule, nom ou prénom)",
            "Filtrer les employés (département, poste, équipe)",
            "Trier les employés"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("RECHERCHE, FILTRAGE ET TRI", options);
            int choix = SaisieHelper.LireChoix(options.Length);
            if (choix == 0) return;

            switch (choix)
            {
                case 1: await RechercherAsync(); break;
                case 2: await FiltrerAsync(); break;
                case 3: await TrierAsync(); break;
            }
            AffichageHelper.Pause();
        }
    }

    private async Task RechercherAsync()
    {
        AffichageHelper.Titre("Recherche d'un employé");
        string terme = SaisieHelper.LireTexte("Matricule, nom ou prénom");

        var resultat = await _api.RechercherEmployesAsync(terme);
        await AfficherResultatAsync(resultat, "Aucun employé ne correspond à cette recherche.");
    }

    private async Task FiltrerAsync()
    {
        AffichageHelper.Titre("Filtrage des employés");

        var refs = await Referentiel.ChargerAsync(_api);
        if (refs == null) return;

        AffichageHelper.Info("Renseignez un ou plusieurs critères (Entrée = ne pas filtrer sur ce critère).");
        int? idDepartement = SaisieHelper.ChoisirIdOptionnel("Département", refs.ChoixDepartements);
        int? idPoste = SaisieHelper.ChoisirIdOptionnel("Poste", refs.ChoixPostes);
        int? idEquipe = SaisieHelper.ChoisirIdOptionnel("Équipe", refs.ChoixEquipes);

        if (!idDepartement.HasValue && !idPoste.HasValue && !idEquipe.HasValue)
        {
            AffichageHelper.Erreur("Aucun critère de filtrage sélectionné.");
            return;
        }

        var resultat = await _api.FiltrerEmployesAsync(idDepartement, idPoste, idEquipe);
        await AfficherResultatAsync(resultat, "Aucun employé ne correspond à ces critères.", refs);
    }

    private async Task TrierAsync()
    {
        AffichageHelper.Titre("Tri des employés");

        var criteres = new (string Cle, string Libelle)[]
        {
            ("nom", "Nom"),
            ("prenom", "Prénom"),
            ("matricule", "Matricule"),
            ("dateNaissance", "Date de naissance")
        };

        AffichageHelper.AfficherMenu(
            "Trier par", criteres.Select(c => c.Libelle).ToArray(), "Annuler");
        int choixCritere = SaisieHelper.LireChoix(criteres.Length);
        if (choixCritere == 0) return;

        AffichageHelper.AfficherMenu("Ordre", new[] { "Croissant", "Décroissant" }, "Annuler");
        int choixOrdre = SaisieHelper.LireChoix(2);
        if (choixOrdre == 0) return;

        var resultat = await _api.TrierEmployesAsync(criteres[choixCritere - 1].Cle, choixOrdre == 1);
        await AfficherResultatAsync(resultat, "Aucun employé à afficher.");
    }

    private async Task AfficherResultatAsync(
        ApiResult<List<EmployeDto>> resultat, string messageVide, Referentiel? refs = null)
    {
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }

        var employes = resultat.Data ?? new List<EmployeDto>();
        if (employes.Count == 0)
        {
            AffichageHelper.Info(messageVide);
            return;
        }

        refs ??= await Referentiel.ChargerAsync(_api);
        AffichageHelper.AfficherEmployes(employes, refs);
    }
}