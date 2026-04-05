using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionMedica.Infrastructure.Repositories;

public class TarifaEspecialidadRepository : ITarifaEspecialidadRepository
{
    private readonly GestionMedicaDbContext _context;

    public TarifaEspecialidadRepository(GestionMedicaDbContext context)
    {
        _context = context;
    }

    public async Task<List<TarifaEspecialidad>> ObtenerTodosAsync()
    {
        return await _context.TarifasEspecialidad
            .Include(t => t.Especialidad)
            .ToListAsync();
    }

    public async Task<TarifaEspecialidad?> ObtenerPorIdAsync(int id)
    {
        return await _context.TarifasEspecialidad
            .Include(t => t.Especialidad)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task CrearAsync(TarifaEspecialidad entity)
    {
        _context.TarifasEspecialidad.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(TarifaEspecialidad entity)
    {
        _context.TarifasEspecialidad.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var entity = await _context.TarifasEspecialidad.FindAsync(id);
        if (entity != null)
        {
            _context.TarifasEspecialidad.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
