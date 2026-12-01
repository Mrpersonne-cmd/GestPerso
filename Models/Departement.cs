namespace GestPerso.Models;

public class Departement
{
    public int IdDepartement { get; set; }
    public string Nom { get; set; } = string.Empty;

    public void ModifierNom(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom ne peut pas être vide.");
        Nom = nom;
    }
}