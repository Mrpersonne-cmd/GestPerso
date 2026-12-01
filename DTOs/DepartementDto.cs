using System.ComponentModel.DataAnnotations;

namespace GestPerso.DTOs;

public class DepartementDto
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant doit être un entier positif.")]
    public int IdDepartement { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; set; } = string.Empty;
}