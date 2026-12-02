using GestPerso.Clients;
using GestPerso.ConsoleUI.Helpers;
using GestPerso.DTOs;

namespace GestPerso.ConsoleUI.Gestionnaire;

/// <summary>Sous-menu de gestion des employés (CRUD, §7.1).</summary>
public class MenuEmploye
{
    // RG06 : décidé par l'équipe, le rattachement à une équipe est facultatif.
    private const bool EquipeObligatoire = false;

    private readonly ApiClient _api;

    public MenuEmploye(ApiClient api)
    {
        _api = api;
    }

    public async Task ExecuterAsync()
    {
        var options = new[]
        {
            "Lister les employés",
            "Consulter un employé",
            "Ajouter un employé",
            "Modifier un employé",
            "Supprimer un employé"
        };

        while (true)
        {
            AffichageHelper.AfficherMenu("GESTION DES EMPLOYÉS", options);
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
        var resultat = await _api.GetEmployesAsync();
        if (!resultat.Succes)
        {
            AffichageHelper.Erreur(resultat.Message);
            return;
        }

        var refs = await Referentiel.ChargerAsync(_api);
        AffichageHelper.AfficherEmployes(resultat.Data ?? new List<EmployeDto>(), refs);
    }

    private async Task ConsulterAsync()
    {
        AffichageHelper.Titre("Consultation d'un employé");
        string matricule = SaisieHelper.LireTexte("Matricule");

        var resultat = await _api.GetEmployeAsync(matricule);
        if (!resultat.Succes || resultat.Data == null)
        {
            AffichageHelper.Erreur(resultat.Succes ? "Employé introuvable." : resultat.Message);
            return;
        }

        var refs = await Referentiel.ChargerAsync(_api);
        AffichageHelper.AfficherDetailEmploye(resultat.Data, refs);
    }

    private async Task AjouterAsync()
    {
        AffichageHelper.Titre("Ajout d'un employé");

        var refs = await Referentiel.ChargerAsync(_api);
        if (refs == null) return;

        if (refs.Departements.Count == 0 || refs.Postes.Count == 0)
        {
            AffichageHelper.Erreur("Créez d'abord au moins un département et un poste (menus 2 et 3).");
            return;
        }
        if (EquipeObligatoire && refs.Equipes.Count == 0)
        {
            AffichageHelper.Erreur("Créez d'abord au moins une équipe (menu 4).");
            return;
        }

        string matricule = SaisieHelper.LireTexte("Matricule");
        string nom = SaisieHelper.LireTexte("Nom");
        string prenom = SaisieHelper.LireTexte("Prénom");
        DateTime dateNaissance = SaisieHelper.LireDate("Date de naissance");
        string? adresse = SaisieHelper.LireTexteOptionnel("Adresse");
        string? telephone = SaisieHelper.LireTexteOptionnel("Téléphone");
        string? email = SaisieHelper.LireEmail("E-mail");
        int idDepartement = SaisieHelper.ChoisirId("Département", refs.ChoixDepartements);
        int idPoste = SaisieHelper.ChoisirId("Poste", refs.ChoixPostes);
        int? idEquipe = ChoisirEquipe(refs, null);

        var employe = new EmployeDto
        {
            Matricule = matricule,
            Nom = nom,
            Prenom = prenom,
            DateNaissance = dateNaissance,
            Adresse = adresse ?? string.Empty,
            Telephone = telephone ?? string.Empty,
            Email = email ?? string.Empty,
            IdDepartement = idDepartement,
            IdPoste = idPoste,
            IdEquipe = idEquipe
        };

        var resultat = await _api.AjouterEmployeAsync(employe);
        AffichageHelper.Notifier(resultat, "Employé ajouté avec succès.");
    }

    private async Task ModifierAsync()
    {
        AffichageHelper.Titre("Modification d'un employé");
        string matricule = SaisieHelper.LireTexte("Matricule de l'employé à modifier");

        var existant = await _api.GetEmployeAsync(matricule);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Employé introuvable." : existant.Message);
            return;
        }

        var refs = await Referentiel.ChargerAsync(_api);
        if (refs == null) return;

        var actuel = existant.Data;
        AffichageHelper.AfficherDetailEmploye(actuel, refs);
        AffichageHelper.Info("Appuyez sur Entrée pour conserver la valeur actuelle.");

        var modifie = new EmployeDto
        {
            Matricule = actuel.Matricule, // le matricule identifie l'employé : non modifiable
            Nom = SaisieHelper.LireTexte("Nom", actuel.Nom),
            Prenom = SaisieHelper.LireTexte("Prénom", actuel.Prenom),
            DateNaissance = SaisieHelper.LireDate("Date de naissance", actuel.DateNaissance),
            Adresse = SaisieHelper.LireTexteOptionnel("Adresse", actuel.Adresse) ?? string.Empty,
            Telephone = SaisieHelper.LireTexteOptionnel("Téléphone", actuel.Telephone) ?? string.Empty,
            Email = SaisieHelper.LireEmail("E-mail", actuel.Email) ?? string.Empty,
            IdDepartement = SaisieHelper.ChoisirId("Département", refs.ChoixDepartements, actuel.IdDepartement),
            IdPoste = SaisieHelper.ChoisirId("Poste", refs.ChoixPostes, actuel.IdPoste),
            IdEquipe = ChoisirEquipe(refs, actuel.IdEquipe)
        };

        var resultat = await _api.ModifierEmployeAsync(actuel.Matricule, modifie);
        AffichageHelper.Notifier(resultat, "Employé modifié avec succès.");
    }

    private async Task SupprimerAsync()
    {
        AffichageHelper.Titre("Suppression d'un employé");
        string matricule = SaisieHelper.LireTexte("Matricule de l'employé à supprimer");

        var existant = await _api.GetEmployeAsync(matricule);
        if (!existant.Succes || existant.Data == null)
        {
            AffichageHelper.Erreur(existant.Succes ? "Employé introuvable." : existant.Message);
            return;
        }

        var refs = await Referentiel.ChargerAsync(_api);
        AffichageHelper.AfficherDetailEmploye(existant.Data, refs);
        Console.WriteLine();

        if (!SaisieHelper.Confirmer("Confirmer la suppression de cet employé ?"))
        {
            AffichageHelper.Info("Suppression annulée.");
            return;
        }

        var resultat = await _api.SupprimerEmployeAsync(matricule);
        AffichageHelper.Notifier(resultat, "Employé supprimé avec succès.");
    }

    private static int? ChoisirEquipe(Referentiel refs, int? defaut)
    {
        if (refs.Equipes.Count == 0)
        {
            AffichageHelper.Info("Aucune équipe existante : l'employé ne sera rattaché à aucune équipe.");
            return null;
        }

        return EquipeObligatoire
            ? SaisieHelper.ChoisirId("Équipe", refs.ChoixEquipes, defaut)
            : SaisieHelper.ChoisirIdOptionnel("Équipe", refs.ChoixEquipes, defaut);
    }
}