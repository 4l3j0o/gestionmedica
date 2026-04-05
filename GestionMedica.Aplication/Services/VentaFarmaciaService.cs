using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionMedica.Domain.Entities;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Aplication.DTOs;

namespace GestionMedica.Aplication.Services
{
    public class VentaFarmaciaService
    {
        private readonly IVentaFarmaciaRepository _repo;

        public VentaFarmaciaService(IVentaFarmaciaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<VentaFarmacia>> ObtenerTodos() => await _repo.ObtenerTodosAsync();

        public async Task<VentaFarmacia?> ObtenerPorId(int id) => await _repo.ObtenerPorIdAsync(id);
        
        // Basic map creation depending on DTO (To be extended)
    }
}
