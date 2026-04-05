using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionMedica.Infrastructure.Repositories;

public class CuentaVisitaRepository : ICuentaVisitaRepository
{
    private readonly GestionMedicaDbContext _context;

    public CuentaVisitaRepository(GestionMedicaDbContext context)
    {
        _context = context;
    }

    public async Task<List<CuentaVisita>> ObtenerTodosAsync()
    {
        return await _context.CuentasVisita
            .Include(c => c.Items)
            .ToListAsync();
    }

    public async Task<CuentaVisita?> ObtenerPorIdAsync(int id)
    {
        return await _context.CuentasVisita
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task CrearAsync(CuentaVisita entity)
    {
        _context.CuentasVisita.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(CuentaVisita entity)
    {
        _context.CuentasVisita.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var entity = await _context.CuentasVisita.FindAsync(id);
        if (entity != null)
        {
            _context.CuentasVisita.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<CuentaVisita?> GetByConsultaIdAsync(int consultaId)
    {
        return await _context.CuentasVisita
            .FirstOrDefaultAsync(c => c.ConsultaId == consultaId);
    }

    public async Task<CuentaVisita?> GetConItemsAsync(int cuentaId)
    {
        return await _context.CuentasVisita
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cuentaId);
    }
}
