using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Interfaces;

namespace GestionMedica.Aplication.Services;

public class FarmaciaService : IFarmaciaService
{
    private readonly IRecetaRepository _recetaRepository;
    private readonly IMedicamentoRepository _medicamentoRepository;
    private readonly IMovimientoInventarioRepository _movimientoInventarioRepository;
    private readonly ILoteRepository _loteRepository;

    public FarmaciaService(
        IRecetaRepository recetaRepository,
        IMedicamentoRepository medicamentoRepository,
        IMovimientoInventarioRepository movimientoInventarioRepository,
        ILoteRepository loteRepository)
    {
        _recetaRepository = recetaRepository;
        _medicamentoRepository = medicamentoRepository;
        _movimientoInventarioRepository = movimientoInventarioRepository;
        _loteRepository = loteRepository;
    }

    public async Task<IEnumerable<RecetaPendienteDto>> GetRecetasPendientesAsync()
    {
        var recetas = await _recetaRepository.GetRecetasPendientesFarmaciaAsync();
        
        var result = new List<RecetaPendienteDto>();
        
        foreach (var receta in recetas)
        {
            var dto = new RecetaPendienteDto
            {
                RecetaId = receta.Id,
                PacienteNombre = receta.AtencionMedica?.Consulta?.Paciente?.Persona?.Nombre + " " + 
                                receta.AtencionMedica?.Consulta?.Paciente?.Persona?.Apellido ?? "Desconocido",
                MedicoNombre = receta.AtencionMedica?.Consulta?.PersonalMedico?.Persona?.Nombre + " " + 
                               receta.AtencionMedica?.Consulta?.PersonalMedico?.Persona?.Apellido ?? "Desconocido",
                FechaEmision = receta.FechaEmision
            };

            foreach (var detalle in receta.DetallesReceta)
            {
                var medicamento = await _medicamentoRepository.ObtenerPorIdAsync(detalle.MedicamentoId);
                if (medicamento != null)
                {
                    var stockActual = await GetStockActual(medicamento.Id);
                    
                    dto.Items.Add(new ItemRecetaDto
                    {
                        MedicamentoNombre = medicamento.Nombre,
                        UbicacionFisica = medicamento.UbicacionFisica ?? "No asignada",
                        CantidadPrescrita = detalle.CantidadRecetada,
                        StockActual = stockActual
                    });
                }
            }
            
            result.Add(dto);
        }
        
        return result;
    }

    public async Task<ResultadoDispensacionDto> ValidarEntregaAsync(int recetaId, int farmaceuticoId)
    {
        var resultado = new ResultadoDispensacionDto();
        
        try
        {
            var receta = await _recetaRepository.GetRecetaConDetallesAsync(recetaId);
            if (receta == null)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = "Receta no encontrada";
                return resultado;
            }

            var medicamentosFaltantes = new List<string>();

            // Validar stock para cada ítem
            foreach (var detalle in receta.DetallesReceta)
            {
                var stockActual = await GetStockActual(detalle.MedicamentoId);
                if (stockActual < detalle.CantidadRecetada)
                {
                    var medicamento = await _medicamentoRepository.ObtenerPorIdAsync(detalle.MedicamentoId);
                    medicamentosFaltantes.Add($"{medicamento?.Nombre}: necesita {detalle.CantidadRecetada}, hay {stockActual}");
                }
            }

            if (medicamentosFaltantes.Any())
            {
                resultado.Exitoso = false;
                resultado.Mensaje = "Stock insuficiente";
                resultado.MedicamentosFaltantes = medicamentosFaltantes;
                return resultado;
            }

            // Descontar stock y crear movimientos
            foreach (var detalle in receta.DetallesReceta)
            {
                await DescontarStock(detalle.MedicamentoId, detalle.CantidadRecetada, "Dispensación receta");
                
                // Crear movimiento de inventario tipo Egreso
                var movimiento = new MovimientoInventario
                {
                    LoteId = 1, // TODO: Obtener lote del medicamento
                    UsuarioId = 1, // TODO: Obtener del contexto
                    TipoMovimiento = "Egreso",
                    Cantidad = detalle.CantidadRecetada,
                    Motivo = $"Dispensación receta ID: {receta.Id}",
                    FechaHora = DateTime.Now
                };
                await _movimientoInventarioRepository.CrearAsync(movimiento);
            }

            // Cambiar estado de receta a entregada
            receta.Estado = "Entregada";
            await _recetaRepository.ActualizarAsync(receta);

            resultado.Exitoso = true;
            resultado.Mensaje = "Receta dispensada exitosamente";
        }
        catch (Exception ex)
        {
            resultado.Exitoso = false;
            resultado.Mensaje = $"Error al procesar la dispensación: {ex.Message}";
        }

        return resultado;
    }

    public async Task<AlertasInventarioDto> GetAlertasInventarioAsync()
    {
        var alertas = new AlertasInventarioDto();
        var medicamentos = await _medicamentoRepository.ObtenerTodosAsync();

        foreach (var medicamento in medicamentos)
        {
            var stockActual = await GetStockActual(medicamento.Id);

            // Alerta de stock bajo
            if (stockActual <= medicamento.StockMinimo)
            {
                alertas.AlertasStockBajo.Add(new AlertaStockDto
                {
                    MedicamentoId = medicamento.Id,
                    Nombre = medicamento.Nombre,
                    StockActual = stockActual,
                    StockMinimo = medicamento.StockMinimo,
                    UbicacionFisica = medicamento.UbicacionFisica ?? "No asignada"
                });
            }

            // Alerta de vencimiento (3 meses por defecto)
            var lotes = await GetLotesVigentes(medicamento.Id);
            foreach (var lote in lotes)
            {
                var diasRestantes = (lote.FechaVencimiento.ToDateTime(TimeOnly.MinValue) - DateTime.Now).Days;
                if (diasRestantes <= 90) // 3 meses
                {
                    alertas.AlertasVencimiento.Add(new AlertaVencimientoDto
                    {
                        MedicamentoId = medicamento.Id,
                        Nombre = medicamento.Nombre,
                        FechaVencimiento = lote.FechaVencimiento.ToDateTime(TimeOnly.MinValue),
                        DiasRestantes = diasRestantes,
                        UbicacionFisica = medicamento.UbicacionFisica ?? "No asignada"
                    });
                }
            }
        }

        return alertas;
    }

    private async Task<int> GetStockActual(int medicamentoId)
    {
        var movimientos = await _movimientoInventarioRepository.ObtenerTodosAsync();
        var lotes = await _loteRepository.ObtenerTodosAsync();
        
        var stockPorLote = lotes
            .Where(l => l.MedicamentoId == medicamentoId)
            .ToDictionary(l => l.Id, l => l.CantidadInicial);

        var entradas = movimientos
            .Where(m => stockPorLote.ContainsKey(m.LoteId) && m.TipoMovimiento == "Entrada")
            .Sum(m => m.Cantidad);
        var salidas = movimientos
            .Where(m => stockPorLote.ContainsKey(m.LoteId) && m.TipoMovimiento == "Egreso")
            .Sum(m => m.Cantidad);
        
        return entradas - salidas;
    }

    private async Task DescontarStock(int medicamentoId, int cantidad, string motivo)
    {
        // Encontrar un lote disponible para este medicamento
        var lotes = await _loteRepository.ObtenerTodosAsync();
        var loteDisponible = lotes
            .Where(l => l.MedicamentoId == medicamentoId && l.StockActual >= cantidad)
            .FirstOrDefault();

        if (loteDisponible == null)
        {
            throw new InvalidOperationException("No hay lote disponible con stock suficiente");
        }

        var movimiento = new MovimientoInventario
        {
            LoteId = loteDisponible.Id,
            UsuarioId = 1, // TODO: Obtener del contexto del usuario actual
            TipoMovimiento = "Egreso",
            Cantidad = cantidad,
            FechaHora = DateTime.Now,
            Motivo = motivo
        };
        
        await _movimientoInventarioRepository.CrearAsync(movimiento);
        
        // Actualizar stock del lote
        loteDisponible.StockActual -= cantidad;
        await _loteRepository.ActualizarAsync(loteDisponible);
    }

    private async Task<List<Lote>> GetLotesVigentes(int medicamentoId)
    {
        var lotes = await _loteRepository.ObtenerTodosAsync();
        var today = DateOnly.FromDateTime(DateTime.Now);
        return lotes
            .Where(l => l.MedicamentoId == medicamentoId && l.FechaVencimiento > today)
            .ToList();
    }
}
