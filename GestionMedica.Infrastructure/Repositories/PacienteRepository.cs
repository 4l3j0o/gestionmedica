using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace GestionMedica.Infrastructure.Repositories
{
    public class PacienteRepository : IPacienteRepository
    {
        private readonly GestionMedicaDbContext _context;

        public PacienteRepository(GestionMedicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Paciente>> ObtenerTodosAsync()
        {
            return await _context.Pacientes.Include(p => p.Persona).ToListAsync();
        }

        public async Task<List<Paciente>> ObtenerPorMedicoAsync(int medicoId)
        {
            // Filtramos pacientes que tengan al menos una consulta con el médico especificado
            return await _context.Consultas
                .Where(c => c.PersonalMedicoId == medicoId)
                .Select(c => c.Paciente!)
                .Distinct()
                .Include(p => p.Persona)
                .ToListAsync();
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }

        public async Task CrearAsync(Paciente entity)
        {
            _context.Pacientes.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Paciente entity)
        {
            _context.Pacientes.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var entity = await ObtenerPorIdAsync(id);
            if (entity != null)
            {
                _context.Pacientes.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> ContarInasistenciasConsecutivasAsync(int pacienteId)
        {
            // Obtener las últimas consultas del paciente ordenadas por fecha
            var consultasRecientes = await _context.Consultas
                .Where(c => c.PacienteId == pacienteId)
                .OrderByDescending(c => c.FechaHora)
                .Take(10) // Últimas 10 consultas
                .ToListAsync();

            int consecutivas = 0;
            foreach (var consulta in consultasRecientes)
            {
                if (consulta.Estado == "Ausente")
                {
                    consecutivas++;
                }
                else if (consulta.Estado == "Atendido")
                {
                    break; // Romper la secuencia
                }
            }

            return consecutivas;
        }

        public async Task MarcarAlertaInasistenciaAsync(int pacienteId)
        {
            // Por ahora, simplemente creamos una notificación
            // En una implementación real, podríamos tener un campo de alerta en Paciente
            var notificacion = new Notificacion
            {
                Tipo = TipoNotificacion.AlertaInasistencia,
                Mensaje = "Paciente con múltiples inasistencias consecutivas",
                Leida = false,
                FechaCreacion = DateTime.Now,
                PacienteId = pacienteId
            };

            _context.Notificaciones.Add(notificacion);
            await _context.SaveChangesAsync();
        }
    }
}