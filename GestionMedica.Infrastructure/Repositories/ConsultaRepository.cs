using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace GestionMedica.Infrastructure.Repositories
{
    public class ConsultaRepository : IConsultaRepository
    {
        private readonly GestionMedicaDbContext _context;

        public ConsultaRepository(GestionMedicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Consulta>> ObtenerTodosAsync()
        {
            return await _context.Consultas.ToListAsync();
        }

        public async Task<Consulta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Consultas.FindAsync(id);
        }

        public async Task CrearAsync(Consulta entity)
        {
            _context.Consultas.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Consulta entity)
        {
            _context.Consultas.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var entity = await ObtenerPorIdAsync(id);
            if (entity != null)
            {
                _context.Consultas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Consulta>> GetAgendaDelDiaAsync(DateTime fecha, int? medicoId)
        {
            var query = _context.Consultas.AsQueryable()
                .Where(c => c.FechaHora.Date == fecha.Date);

            if (medicoId.HasValue)
            {
                query = query.Where(c => c.PersonalMedicoId == medicoId.Value);
            }

            var consultas = await query
                .Include(c => c.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(c => c.PersonalMedico)
                    .ThenInclude(pm => pm.Persona)
                .OrderBy(c => c.FechaHora)
                .ToListAsync();

            return consultas;
        }

        public async Task<bool> TieneConflictoHorarioAsync(int medicoId, DateTime fechaHora, int duracionMin)
        {
            var horaFin = fechaHora.AddMinutes(duracionMin);
            
            var consultasSolapadas = await _context.Consultas
                .Where(c => c.PersonalMedicoId == medicoId 
                    && c.FechaHora.Date == fechaHora.Date
                    && c.Estado != "Cancelado"
                    && c.Estado != "Ausente"
                    && (
                        (c.FechaHora < fechaHora && c.FechaHora.AddMinutes(30) > fechaHora) ||
                        (c.FechaHora >= fechaHora && c.FechaHora < horaFin) ||
                        (c.FechaHora < horaFin && c.FechaHora.AddMinutes(30) > horaFin)
                    ))
                .AnyAsync();

            return consultasSolapadas;
        }
    }
}