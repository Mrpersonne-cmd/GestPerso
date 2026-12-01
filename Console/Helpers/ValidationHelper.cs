using System.Globalization;
using System.Net.Mail;

namespace GestPerso.ConsoleUI.Helpers;

/// <summary>
/// Contrôles de format côté console (RG02, RG03). L'unicité du matricule et l'existence
/// des références restent vérifiées par l'API (RG01, RG04-RG06, RG13).
/// </summary>
public static class ValidationHelper
{
    private static readonly string[] FormatsDate = { "yyyy-MM-dd", "dd/MM/yyyy" };

    public static bool EstNonVide(string? valeur) => !string.IsNullOrWhiteSpace(valeur);

    /// <summary>RG03 : format d'e-mail valide (présence d'un domaine avec un point).</summary>
    public static bool EstEmailValide(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        string valeur = email.Trim();
        try
        {
            var adresse = new MailAddress(valeur);
            return adresse.Address == valeur && adresse.Host.Contains('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool EstDateValide(string? saisie, out DateTime date) =>
        DateTime.TryParseExact(saisie?.Trim(), FormatsDate, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);

    /// <summary>Date valide, postérieure à 1900 et non située dans le futur.</summary>
    public static bool EstDateNaissanceValide(string? saisie, out DateTime date) =>
        EstDateValide(saisie, out date) && date >= new DateTime(1900, 1, 1) && date <= DateTime.Today;

    public static bool EstEntierPositif(string? saisie, out int valeur) =>
        int.TryParse(saisie?.Trim(), out valeur) && valeur > 0;
}