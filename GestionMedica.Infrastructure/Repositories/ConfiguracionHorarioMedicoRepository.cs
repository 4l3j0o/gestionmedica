using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionMedica.Infrastructure.Repositories;

public class ConfiguracionHorarioMedicoRepository : IConfiguracionHorarioMedicoRepository
{
    private readonly GestionMedicaDbContext _context;

    public ConfiguracionHorarioMedicoRepository(GestionMedicaDbContext context)
    {
        _context = context;
    }

    public async Task<List<ConfiguracionHorarioMedico>> ObtenerTodosAsync()
    {
        return await _context.ConfiguracionesHorarioMedico
            .Include(c => c.PersonalMedico)
                .ThenInclude(pm => pm.Persona)
            .ToListAsync();
    }

    public async Task<ConfiguracionHorarioMedico?> ObtenerPorIdAsync(int id)
    {
        return await _context.ConfiguracionesHorarioMedico
            .Include(c => c.PersonalMedico)
                .ThenInclude(pm => pm.Persona)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task CrearAsync(ConfiguracionHorarioMedico entity)
    {
        _context.ConfiguracionesHorarioMedico.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(ConfiguracionHorarioMedico entity)
    {
        _context.ConfiguracionesHorarioMedico.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var entity = await _context.ConfiguracionesHorarioMedico.FindAsync(id);
        if (entity != null)
        {
            _context.ConfiguracionesHorarioMedico.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<ConfiguracionHorarioMedico>> ObtenerPorMedicoYDiaAsync(int medicoId, DiaSemana diaSemana)
    {
        return await _context.ConfiguracionesHorarioMedico
            .Where(c => c.PersonalMedicoId == medicoId && c.DiaSemana == diaSemana)
            .ToListAsync();
    }
}
