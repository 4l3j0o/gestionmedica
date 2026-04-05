using System;
using System.ComponentModel.DataAnnotations;

namespace GestionMedica.Aplication.DTOs;

public class UsuarioDTO
{
    public int? Id { get; set; }

    [Required]
    public int PersonaId { get; set; }

    [Required]
    [MaxLength(70)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}