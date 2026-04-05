using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Interfaces;

public interface ICuentaVisitaService
{
    Task<CuentaVisitaDto> AbrirCuentaAsync(int consultaId, int pacienteId);
    Task AgregarItemAsync(int cuentaId, string concepto, decimal monto, TipoItem tipo);
    Task<ReciboPagoDto> RegistrarCobroAsync(int cuentaId, string metodoPago);
    Task<CuentaVisitaDto> GetCuentaByConsultaAsync(int consultaId);
}
