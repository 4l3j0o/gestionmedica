using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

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
            return await _context.Pacientes.ToListAsync();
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
    }
}