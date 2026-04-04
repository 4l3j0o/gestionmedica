using System;
using System.Collections.Generic;
using System.Text;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
namespace GestionMedica.Aplication.Services
{
    public class PersonaService
    {
        private readonly IPersonaRepository _repo;
        public PersonaService (IPersonaRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(PersonaDTO dto)
        {
            var persona = new Persona
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Ci = dto.Ci,
                Direccion = "",
                Telefono = "",
                LugarNacimiento = "",
                FechaNac = DateOnly.FromDateTime(DateTime.Now)
            };
            await _repo.CrearAsync(persona);
        }
    }
}
