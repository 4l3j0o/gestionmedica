using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;

namespace GestionMedica.Aplication.Services
{
    public class AtencionMedicaService
    {
        private readonly IAtencionMedicaRepository _repo;
        private readonly IConsultaRepository _consultaRepo;

        public AtencionMedicaService(IAtencionMedicaRepository repo, IConsultaRepository consultaRepo)
        {
            _repo = repo;
            _consultaRepo = consultaRepo;
        }

        public async Task<List<AtencionMedica>> ObtenerTodos() => await _repo.ObtenerTodosAsync();
        public async Task<AtencionMedica?> ObtenerPorId(int id) => await _repo.ObtenerPorIdAsync(id);

        public async Task Crear(AtencionMedicaDTO dto)
        {
            if (dto.ConsultaId <= 0) throw new Exception("ConsultaId inválido.");
            if (dto.PersonalMedicoId <= 0) throw new Exception("PersonalMedicoId inválido.");
            
            // Relación 1:1, asegurarnos que la consulta exista:
            var consulta = await _consultaRepo.ObtenerPorIdAsync(dto.ConsultaId);
            if (consulta == null) throw new Exception("La consulta asociada no existe.");
            
            var entity = new AtencionMedica
            {
                ConsultaId = dto.ConsultaId,
                PersonalMedicoId = dto.PersonalMedicoId,
                MotivoConsulta = dto.MotivoConsulta,
                Sintomas = dto.Sintomas,
                Tratamiento = dto.Tratamiento,
                FechaHora = dto.FechaHora
            };
            await _repo.CrearAsync(entity);
        }

        public async Task Actualizar(int id, AtencionMedicaDTO dto)
        {
            var entity = await _repo.ObtenerPorIdAsync(id);
            if (entity != null)
            {
                // BLOQUEAR EDICIÓN DIRECTA - Solo permite a través de fe de errata
                if (!entity.EsFeDeErrata)
                {
                    throw new InvalidOperationException("No se puede editar directamente una atención médica. Use el proceso de fe de errata.");
                }

                if (dto.ConsultaId <= 0) throw new Exception("ConsultaId inválido.");
                if (dto.PersonalMedicoId <= 0) throw new Exception("PersonalMedicoId inválido.");

                entity.ConsultaId = dto.ConsultaId;
                entity.PersonalMedicoId = dto.PersonalMedicoId;
                entity.MotivoConsulta = dto.MotivoConsulta;
                entity.Sintomas = dto.Sintomas;
                entity.Tratamiento = dto.Tratamiento;
                entity.FechaHora = dto.FechaHora;
                
                await _repo.ActualizarAsync(entity);
            }
            else throw new Exception("Registro no encontrado");
        }

        public async Task Eliminar(int id) => await _repo.EliminarAsync(id);
    }
}