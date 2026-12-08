 namespace GestPerso.ConsoleUI.Helpers;

/// <summary>
/// Lecture et validation des saisies au clavier. Chaque méthode boucle jusqu'à obtenir
/// une valeur valide, avec un message d'erreur compréhensible.
/// </summary>
public static class SaisieHelper
{
    private static string LireLigne()
    {
        string? ligne = Console.ReadLine();
        if (ligne == null) throw new EndOfStreamException("Entrée console fermée.");
        return ligne.Trim();
    }

    /// <summary>Texte obligatoire. Avec une valeur par défaut, Entrée la conserve.</summary>
    public static string LireTexte(string libelle, string? defaut = null)
    {
        while (true)
        {
            Console.Write(defaut == null ? $"{libelle} : " : $"{libelle} [{defaut}] : ");
            string saisie = LireLigne();
            if (saisie.Length == 0 && defaut != null) return defaut;
            if (ValidationHelper.EstNonVide(saisie)) return saisie;
            AffichageHelper.Erreur("Ce champ est obligatoire.");
        }
    }

    /// <summary>Texte facultatif. Entrée conserve la valeur par défaut ; "-" efface la valeur.</summary>
    public static string? LireTexteOptionnel(string libelle, string? defaut = null)
    {
        Console.Write(defaut == null
            ? $"{libelle} (facultatif) : "
            : $"{libelle} [{defaut}] (\"-\" pour effacer) : ");
        string saisie = LireLigne();
        if (saisie.Length == 0) return defaut;
        if (saisie == "-") return null;
        return saisie;
    }

    /// <summary>E-mail facultatif, vérifié s'il est renseigné (RG03).</summary>
    public static string? LireEmail(string libelle, string? defaut = null)
    {
        while (true)
        {
            string? saisie = LireTexteOptionnel(libelle, defaut);
            if (saisie == null || ValidationHelper.EstEmailValide(saisie)) return saisie;
            AffichageHelper.Erreur("Adresse e-mail invalide (exemple : nom@domaine.com).");
        }
    }

    public static DateTime LireDate(string libelle, DateTime? defaut = null)
    {
        while (true)
        {
            Console.Write(defaut.HasValue
                ? $"{libelle} [{defaut.Value:yyyy-MM-dd}] : "
                : $"{libelle} (AAAA-MM-JJ ou JJ/MM/AAAA) : ");
            string saisie = LireLigne();
            if (saisie.Length == 0 && defaut.HasValue) return defaut.Value;
            if (ValidationHelper.EstDateNaissanceValide(saisie, out DateTime date)) return date;
            AffichageHelper.Erreur("Date invalide ou dans le futur. Formats acceptés : AAAA-MM-JJ ou JJ/MM/AAAA.");
        }
    }

    /// <summary>Identifiant saisi manuellement (RG07) : entier strictement positif.</summary>
    public static int LireIdentifiant(string libelle, int? defaut = null)
    {
        while (true)
        {
            Console.Write(defaut.HasValue ? $"{libelle} [{defaut.Value}] : " : $"{libelle} : ");
            string saisie = LireLigne();
            if (saisie.Length == 0 && defaut.HasValue) return defaut.Value;
            if (ValidationHelper.EstEntierPositif(saisie, out int valeur)) return valeur;
            AffichageHelper.Erreur("Veuillez saisir un nombre entier strictement positif.");
        }
    }

    /// <summary>Choix dans un menu numéroté : retourne un entier entre 0 et max.</summary>
    public static int LireChoix(int max)
    {
        while (true)
        {
            Console.Write("Votre choix : ");
            string saisie = LireLigne();
            if (int.TryParse(saisie, out int choix) && choix >= 0 && choix <= max) return choix;
            AffichageHelper.Erreur($"Veuillez saisir un nombre entre 0 et {max}.");
        }
    }

    /// <summary>Confirmation o/n (obligatoire avant toute suppression).</summary>
    public static bool Confirmer(string question)
    {
        while (true)
        {
            Console.Write($"{question} (o/n) : ");
            string saisie = LireLigne().ToLowerInvariant();
            if (saisie is "o" or "oui") return true;
            if (saisie is "n" or "non") return false;
            AffichageHelper.Erreur("Répondez par 'o' (oui) ou 'n' (non).");
        }
    }

    /// <summary>Sélection obligatoire d'un élément existant parmi une liste affichée.</summary>
    public static int ChoisirId(string titre, IReadOnlyCollection<(int Id, string Libelle)> elements, int? defaut = null) =>
        ChoisirIdInterne(titre, elements, defaut, optionnel: false)!.Value;

    /// <summary>Sélection facultative : Entrée = aucun (ou valeur par défaut), "-" = aucun.</summary>
    public static int? ChoisirIdOptionnel(string titre, IReadOnlyCollection<(int Id, string Libelle)> elements, int? defaut = null) =>
        ChoisirIdInterne(titre, elements, defaut, optionnel: true);

    private static int? ChoisirIdInterne(
        string titre, IReadOnlyCollection<(int Id, string Libelle)> elements, int? defaut, bool optionnel)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {titre} --");
        foreach (var element in elements)
            Console.WriteLine($"   {element.Id} - {element.Libelle}");

        string suffixe = defaut.HasValue
            ? $" [{defaut.Value}]"
            : optionnel ? " (Entrée = aucun)" : string.Empty;

        while (true)
        {
            Console.Write($"Identifiant ({titre}){suffixe} : ");
            string saisie = LireLigne();

            if (optionnel && saisie == "-") return null;
            if (saisie.Length == 0)
            {
                if (defaut.HasValue) return defaut;
                if (optionnel) return null;
                AffichageHelper.Erreur("Ce choix est obligatoire.");
                continue;
            }

            if (int.TryParse(saisie, out int id) && elements.Any(e => e.Id == id)) return id;
            AffichageHelper.Erreur("Identifiant inexistant : choisissez un identifiant de la liste.");
        }
    }
}