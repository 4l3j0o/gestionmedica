using System.Collections.Generic;
using System.Threading.Tasks;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GestionMedica.Infrastructure.Repositories
{
    public class RecetaRepository : IRecetaRepository
    {
        private readonly GestionMedicaDbContext _context;

        public RecetaRepository(GestionMedicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Receta>> ObtenerTodosAsync() => await _context.Set<Receta>().ToListAsync();

        public async Task<Receta?> ObtenerPorIdAsync(int id) => await _context.Set<Receta>().FindAsync(id);

        public async Task CrearAsync(Receta entity)
        {
            _context.Set<Receta>().Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Receta entity)
        {
            _context.Set<Receta>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var entity = await _context.Set<Receta>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<Receta>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Receta>> GetRecetasPendientesFarmaciaAsync()
        {
            // Por ahora retornamos todas las recetas sin filtro de estado
            // TODO: Agregar campo Estado a Receta cuando se implemente
            return await _context.Recetas
                .Include(r => r.DetallesReceta)
                .Include(r => r.AtencionMedica)
                    .ThenInclude(am => am.Consulta)
                        .ThenInclude(c => c.Paciente)
                            .ThenInclude(p => p.Persona)
                .Include(r => r.AtencionMedica)
                    .ThenInclude(am => am.Consulta)
                        .ThenInclude(c => c.PersonalMedico)
                            .ThenInclude(pm => pm.Persona)
                .ToListAsync();
        }

        public async Task<Receta?> GetRecetaConDetallesAsync(int id)
        {
            return await _context.Recetas
                .Where(r => r.Id == id)
                .Include(r => r.DetallesReceta)
                .Include(r => r.AtencionMedica)
                .FirstOrDefaultAsync();
        }
    }
}
