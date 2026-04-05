using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;

namespace GestionMedica.Aplication.Services
{
    public class PacienteService
    {
        private readonly IPacienteRepository _repo;
        private readonly IPersonaRepository _personaRepo;

        public PacienteService(IPacienteRepository repo, IPersonaRepository personaRepo)
        {
            _repo = repo;
            _personaRepo = personaRepo;
        }

        public async Task<List<Paciente>> ObtenerTodos() => await _repo.ObtenerTodosAsync();
        public async Task<Paciente?> ObtenerPorId(int id) => await _repo.ObtenerPorIdAsync(id);

        public async Task Crear(PacienteDTO dto)
        {
            // Handle Unified Case: create Persona first if it's provided in the DTO
            if (dto.Persona != null && dto.PersonaId == 0)
            {
                var persona = new Persona
                {
                    Nombre = dto.Persona.Nombre,
                    Apellido = dto.Persona.Apellido,
                    Ci = dto.Persona.Ci,
                    FechaNac = dto.Persona.FechaNac,
                    Direccion = dto.Persona.Direccion,
                    Telefono = dto.Persona.Telefono,
                    LugarNacimiento = dto.Persona.LugarNacimiento
                };
                await _personaRepo.CrearAsync(persona);
                dto.PersonaId = persona.Id;
            }

            var entity = new Paciente
            {
                PersonaId = dto.PersonaId,
                TipoSangre = dto.TipoSangre,
                Alergias = dto.Alergias,
                Antecedentes = dto.Antecedentes
            };
            await _repo.CrearAsync(entity);
        }

        public async Task Actualizar(int id, PacienteDTO dto)
        {
            var entity = await _repo.ObtenerPorIdAsync(id);
            if (entity != null)
            {
                entity.PersonaId = dto.PersonaId;
                entity.TipoSangre = dto.TipoSangre;
                entity.Alergias = dto.Alergias;
                entity.Antecedentes = dto.Antecedentes;
                await _repo.ActualizarAsync(entity);
            }
            else throw new Exception("Paciente no encontrado");
        }

        public async Task Eliminar(int id) => await _repo.EliminarAsync(id);
    }
}