using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GestionMedica.Domain.Entities;

public enum EstadoCuentaVisita
{
    Abierta = 1,
    Pagada = 2,
    Anulada = 3
}

public enum TipoItemCuenta
{
    ConsultaBase = 1,
    Derivacion = 2,
    Procedimiento = 3,
    Medicamento = 4
}

[Index(nameof(ConsultaId), IsUnique = true)]
public class CuentaVisita
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PacienteId { get; set; }

    [Required]
    public int ConsultaId { get; set; }

    [Required]
    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    [Required]
    public EstadoCuentaVisita Estado { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public ICollection<ItemCuentaVisita> Items { get; set; } = new List<ItemCuentaVisita>();

    [ForeignKey(nameof(PacienteId))]
    public Paciente? Paciente { get; set; }

    [ForeignKey(nameof(ConsultaId))]
    public Consulta? Consulta { get; set; }
}

public class ItemCuentaVisita
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CuentaVisitaId { get; set; }

    [Required]
    [MaxLength(200)]
    public required string Concepto { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Monto { get; set; }

    [Required]
    public TipoItemCuenta Tipo { get; set; }

    [ForeignKey(nameof(CuentaVisitaId))]
    public CuentaVisita? CuentaVisita { get; set; }
}
