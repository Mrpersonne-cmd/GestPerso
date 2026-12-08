using System.ComponentModel.DataAnnotations;

namespace GestPerso.DTOs;

public class PosteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant doit être un entier positif.")]
    public int IdPoste { get; set; }

    [Required(ErrorMessage = "L'intitulé est obligatoire.")]
    public string Intitule { get; set; } = string.Empty;
}