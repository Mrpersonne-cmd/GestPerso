namespace GestPerso.Models;

public class Equipe
{
    public int IdEquipe { get; set; }
    public string Description { get; set; } = string.Empty;

    public void ModifierDescription(string description)
    {
        Description = description.Trim();
    }
}