using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;

namespace GestionMedica.Aplication.Services
{
    public class PersonaService
    {
        private readonly IPersonaRepository _repo;

        public PersonaService(IPersonaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Persona>> ObtenerTodos()
        {
            return await _repo.ObtenerTodosAsync();
        }

        public async Task<Persona?> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorIdAsync(id);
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

        public async Task Actualizar(int id, PersonaDTO dto)
        {
            var persona = await _repo.ObtenerPorIdAsync(id);
            if (persona != null)
            {
                persona.Nombre = dto.Nombre;
                persona.Apellido = dto.Apellido;
                persona.Ci = dto.Ci;
                await _repo.ActualizarAsync(persona);
            }
            else
            {
                throw new Exception("Persona no encontrada");
            }
        }

        public async Task Eliminar(int id)
        {
            await _repo.EliminarAsync(id);
        }
    }
}
