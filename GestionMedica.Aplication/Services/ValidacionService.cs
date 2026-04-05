using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Interfaces;

namespace GestionMedica.Aplication.Services;

public class ValidacionService : IValidacionService
{
    private readonly IConsultaRepository _consultaRepository;
    private readonly IAtencionMedicaRepository _atencionMedicaRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public ValidacionService(
        IConsultaRepository consultaRepository,
        IAtencionMedicaRepository atencionMedicaRepository,
        IUsuarioRepository usuarioRepository)
    {
        _consultaRepository = consultaRepository;
        _atencionMedicaRepository = atencionMedicaRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<bool> PuedeEditarConsultaAsync(int consultaId, int usuarioId, string rol)
    {
        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            return false;
        }

        // Director puede editar siempre
        if (rol == "Director")
        {
            return true;
        }

        // Médico que creó la consulta puede editar
        if (rol == "Medico" && consulta.UsuarioId == usuarioId)
        {
            return true;
        }

        // Enfermera puede editar solo si no tiene AtencionMedica
        if (rol == "Enfermera")
        {
            var atencion = await _atencionMedicaRepository.ObtenerPorConsultaIdAsync(consultaId);
            return atencion == null;
        }

        return false;
    }

    public async Task<bool> PuedeEditarAtencionMedicaAsync(int atencionId, int usuarioId, string rol)
    {
        var atencion = await _atencionMedicaRepository.ObtenerPorIdAsync(atencionId);
        if (atencion == null)
        {
            return false;
        }

        // Director puede editar siempre
        if (rol == "Director")
        {
            return true;
        }

        // Médico que creó la atención puede editar
        if (rol == "Medico" && atencion.PersonalMedicoId == usuarioId)
        {
            return true;
        }

        // Enfermera nunca puede editar atención médica (solo consulta)
        if (rol == "Enfermera")
        {
            return false;
        }

        return false;
    }

    public async Task<ResultadoValidacionDto> ValidarModificacionAsync(int consultaId, int usuarioId, string rol)
    {
        var resultado = new ResultadoValidacionDto();

        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            resultado.Permitido = false;
            resultado.Mensaje = "Consulta no encontrada";
            return resultado;
        }

        // Director siempre puede editar
        if (rol == "Director")
        {
            resultado.Permitido = true;
            resultado.Mensaje = "Director puede editar cualquier consulta";
            return resultado;
        }

        // Médico: puede editar su propia consulta
        if (rol == "Medico")
        {
            if (consulta.UsuarioId == usuarioId)
            {
                resultado.Permitido = true;
                resultado.Mensaje = "Médico puede editar su propia consulta";
            }
            else
            {
                resultado.Permitido = false;
                resultado.Mensaje = "Médico solo puede editar sus propias consultas";
                resultado.MotivoBloqueo = "No es el médico creador";
            }
            return resultado;
        }

        // Enfermera: puede editar solo si no tiene atención médica
        if (rol == "Enfermera")
        {
            var atencion = await _atencionMedicaRepository.ObtenerPorConsultaIdAsync(consultaId);
            if (atencion == null)
            {
                resultado.Permitido = true;
                resultado.Mensaje = "Enfermera puede editar consulta sin atención médica";
            }
            else
            {
                resultado.Permitido = false;
                resultado.Mensaje = "Enfermera no puede editar consulta con atención médica";
                resultado.MotivoBloqueo = "Consulta ya tiene atención médica registrada";
                resultado.RequiereFeDeErrata = true;
            }
            return resultado;
        }

        resultado.Permitido = false;
        resultado.Mensaje = "Rol no autorizado para editar consultas";
        return resultado;
    }

    public async Task AgregarFeDeErrataAsync(int consultaId, int usuarioId, string motivo)
    {
        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            throw new ArgumentException("Consulta no encontrada");
        }

        var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId);
        var nombreUsuario = usuario?.Persona?.Nombre + " " + usuario?.Persona?.Apellido ?? "Desconocido";
        var rolUsuario = "Usuario"; // TODO: Obtener rol real del usuario

        // Agregar fe de errata a la consulta
        var feDeErrata = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {nombreUsuario} ({rolUsuario}): {motivo}";
        
        if (string.IsNullOrEmpty(consulta.FeDeErrata))
        {
            consulta.FeDeErrata = feDeErrata;
        }
        else
        {
            consulta.FeDeErrata += "\n" + feDeErrata;
        }

        await _consultaRepository.ActualizarAsync(consulta);
    }
}
