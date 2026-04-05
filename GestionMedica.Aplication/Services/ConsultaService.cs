using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;

namespace GestionMedica.Aplication.Services
{
    public class ConsultaService
    {
        private readonly IConsultaRepository _repo;

        public ConsultaService(IConsultaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Consulta>> ObtenerTodos() => await _repo.ObtenerTodosAsync();
        
        public async Task<List<Consulta>> ObtenerPorMedico(int medicoId)
        {
            var todas = await _repo.ObtenerTodosAsync();
            return todas.Where(c => c.PersonalMedicoId == medicoId).ToList();
        }

        public async Task<Consulta?> ObtenerPorId(int id) => await _repo.ObtenerPorIdAsync(id);

        public async Task Crear(ConsultaDTO dto)
        {
            if (dto.PacienteId <= 0) throw new Exception("PacienteId inválido.");
            if (dto.PersonalMedicoId <= 0) throw new Exception("PersonalMedicoId inválido.");
            if (dto.UsuarioId <= 0) throw new Exception("UsuarioId inválido.");
            if (dto.Precio < 0) throw new Exception("El precio no puede ser negativo.");
            
            var entity = new Consulta
            {
                PacienteId = dto.PacienteId,
                PersonalMedicoId = dto.PersonalMedicoId,
                UsuarioId = dto.UsuarioId,
                FechaHora = dto.FechaHora,
                Estado = dto.Estado,
                Precio = dto.Precio
            };
            await _repo.CrearAsync(entity);
        }

        public async Task Actualizar(int id, ConsultaDTO dto)
        {
            var entity = await _repo.ObtenerPorIdAsync(id);
            if (entity != null)
            {
                if (dto.PacienteId <= 0) throw new Exception("PacienteId inválido.");
                if (dto.PersonalMedicoId <= 0) throw new Exception("PersonalMedicoId inválido.");
                if (dto.UsuarioId <= 0) throw new Exception("UsuarioId inválido.");
                if (dto.Precio < 0) throw new Exception("El precio no puede ser negativo.");
                
                entity.PacienteId = dto.PacienteId;
                entity.PersonalMedicoId = dto.PersonalMedicoId;
                entity.UsuarioId = dto.UsuarioId;
                entity.FechaHora = dto.FechaHora;
                entity.Estado = dto.Estado;
                entity.Precio = dto.Precio;
                await _repo.ActualizarAsync(entity);
            }
            else throw new Exception("Registro no encontrado");
        }

        public async Task Eliminar(int id) => await _repo.EliminarAsync(id);
    }
}