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

        public PacienteService(IPacienteRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Paciente>> ObtenerTodos() => await _repo.ObtenerTodosAsync();
        public async Task<Paciente?> ObtenerPorId(int id) => await _repo.ObtenerPorIdAsync(id);

        public async Task Crear(PacienteDTO dto)
        {
            if (dto.PersonaId <= 0) throw new Exception("PersonaId inválido.");
            
            var entity = new Paciente
            {
                PersonaId = dto.PersonaId,
                TipoSangre = dto.TipoSangre
            };
            await _repo.CrearAsync(entity);
        }

        public async Task Actualizar(int id, PacienteDTO dto)
        {
            var entity = await _repo.ObtenerPorIdAsync(id);
            if (entity != null)
            {
                if (dto.PersonaId <= 0) throw new Exception("PersonaId inválido.");
                entity.PersonaId = dto.PersonaId;
                entity.TipoSangre = dto.TipoSangre;
                await _repo.ActualizarAsync(entity);
            }
            else throw new Exception("Registro no encontrado");
        }

        public async Task Eliminar(int id) => await _repo.EliminarAsync(id);
    }
}