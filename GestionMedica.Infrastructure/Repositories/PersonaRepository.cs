using GestionMedica.Domain.Entities;
using GestionMedica.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace GestionMedica.Infrastructure.Repositories
{
    public class PersonaRepository
    {
        private readonly GestionMedicaDbContext _context;

        public PersonaRepository(GestionMedicaDbContext context)
        {
            _context = context;
        }

        public async Task CrearAsync(Persona persona)
        {
            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();
        }
    }
}
