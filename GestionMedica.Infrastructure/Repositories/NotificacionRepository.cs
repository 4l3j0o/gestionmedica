using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionMedica.Infrastructure.Repositories;

public class NotificacionRepository : INotificacionRepository
{
    private readonly GestionMedicaDbContext _context;

    public NotificacionRepository(GestionMedicaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Notificacion>> ObtenerTodosAsync()
    {
        return await _context.Notificaciones
            .Include(n => n.Paciente)
                .ThenInclude(p => p.Persona)
            .Include(n => n.Consulta)
            .OrderByDescending(n => n.FechaCreacion)
            .ToListAsync();
    }

    public async Task<Notificacion?> ObtenerPorIdAsync(int id)
    {
        return await _context.Notificaciones
            .Include(n => n.Paciente)
                .ThenInclude(p => p.Persona)
            .Include(n => n.Consulta)
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task CrearAsync(Notificacion entity)
    {
        _context.Notificaciones.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Notificacion entity)
    {
        _context.Notificaciones.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var entity = await _context.Notificaciones.FindAsync(id);
        if (entity != null)
        {
            _context.Notificaciones.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Notificacion>> ObtenerNoLeidasAsync()
    {
        return await _context.Notificaciones
            .Where(n => !n.Leida)
            .Include(n => n.Paciente)
                .ThenInclude(p => p.Persona)
            .Include(n => n.Consulta)
            .OrderByDescending(n => n.FechaCreacion)
            .ToListAsync();
    }
}
