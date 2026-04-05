using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionMedica.Infrastructure.Repositories
{
    public class PersonalMedicoRepository : IPersonalMedicoRepository
    {
        private readonly GestionMedicaDbContext _context;

        public PersonalMedicoRepository(GestionMedicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<PersonalMedico>> ObtenerTodosAsync()
        {
            return await _context.PersonalMedicos.ToListAsync();
        }

        public async Task<PersonalMedico?> ObtenerPorIdAsync(int id)
        {
            return await _context.PersonalMedicos.FindAsync(id);
        }

        public async Task CrearAsync(PersonalMedico entity)
        {
            _context.PersonalMedicos.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(PersonalMedico entity)
        {
            _context.PersonalMedicos.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var entity = await ObtenerPorIdAsync(id);
            if (entity != null)
            {
                _context.PersonalMedicos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}