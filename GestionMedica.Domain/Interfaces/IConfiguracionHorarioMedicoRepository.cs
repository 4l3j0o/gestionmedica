using GestionMedica.Domain.Entities;

namespace GestionMedica.Domain.Interfaces;

public interface IConfiguracionHorarioMedicoRepository
{
    Task<List<ConfiguracionHorarioMedico>> ObtenerTodosAsync();
    Task<ConfiguracionHorarioMedico?> ObtenerPorIdAsync(int id);
    Task CrearAsync(ConfiguracionHorarioMedico entity);
    Task ActualizarAsync(ConfiguracionHorarioMedico entity);
    Task EliminarAsync(int id);
    Task<List<ConfiguracionHorarioMedico>> ObtenerPorMedicoYDiaAsync(int medicoId, DiaSemana diaSemana);
}
