using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionMedica.Domain.Entities;

public enum DiaSemana
{
    Lunes = 1,
    Martes = 2,
    Miercoles = 3,
    Jueves = 4,
    Viernes = 5,
    Sabado = 6,
    Domingo = 7
}

public class ConfiguracionHorarioMedico
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PersonalMedicoId { get; set; }

    [Required]
    public DiaSemana DiaSemana { get; set; }

    [Required]
    public TimeSpan HoraInicio { get; set; }

    [Required]
    public TimeSpan HoraFin { get; set; }

    [Required]
    public int DuracionCitaMinutos { get; set; } = 15;

    [ForeignKey(nameof(PersonalMedicoId))]
    public PersonalMedico? PersonalMedico { get; set; }
}
