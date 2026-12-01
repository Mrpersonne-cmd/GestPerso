namespace GestPerso.Models;

public class Poste
{
    public int IdPoste {get; set; }
    public string Intitule {get; set; } = string.Empty;

    public void ModifierIntitule(string intitule)
    {
        if (string.IsNullOrWhiteSpace(intitule))
        {
            throw new ArgumentException("l'intitule ne peut pas être vide");
            Intitule = intitule;
        }
        
    }
}