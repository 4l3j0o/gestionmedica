using GestionMedica.Domain.Interfaces;
using GestionMedica.Domain.Entities;
using GestionMedica.Aplication.DTOs;
using GestionMedica.Aplication.Interfaces;

namespace GestionMedica.Aplication.Services;

public class CuentaVisitaService : ICuentaVisitaService
{
    private readonly ICuentaVisitaRepository _cuentaVisitaRepository;
    private readonly ITarifaEspecialidadRepository _tarifaEspecialidadRepository;
    private readonly IConsultaRepository _consultaRepository;
    private readonly IFacturaRepository _facturaRepository;
    private readonly IMetodoPagoRepository _metodoPagoRepository;

    public CuentaVisitaService(
        ICuentaVisitaRepository cuentaVisitaRepository,
        ITarifaEspecialidadRepository tarifaEspecialidadRepository,
        IConsultaRepository consultaRepository,
        IFacturaRepository facturaRepository,
        IMetodoPagoRepository metodoPagoRepository)
    {
        _cuentaVisitaRepository = cuentaVisitaRepository;
        _tarifaEspecialidadRepository = tarifaEspecialidadRepository;
        _consultaRepository = consultaRepository;
        _facturaRepository = facturaRepository;
        _metodoPagoRepository = metodoPagoRepository;
    }

    public async Task<CuentaVisitaDto> AbrirCuentaAsync(int consultaId, int pacienteId)
    {
        // Verificar si ya existe una cuenta para esta consulta
        var cuentaExistente = await _cuentaVisitaRepository.GetByConsultaIdAsync(consultaId);
        if (cuentaExistente != null)
        {
            throw new InvalidOperationException("Ya existe una cuenta para esta consulta");
        }

        // Obtener la consulta para determinar la especialidad
        var consulta = await _consultaRepository.ObtenerPorIdAsync(consultaId);
        if (consulta == null)
        {
            throw new ArgumentException("Consulta no encontrada");
        }

        // Crear la cuenta
        var cuenta = new CuentaVisita
        {
            PacienteId = pacienteId,
            ConsultaId = consultaId,
            FechaApertura = DateTime.Now,
            Estado = EstadoCuentaVisita.Abierta,
            Total = 0
        };

        await _cuentaVisitaRepository.CrearAsync(cuenta);

        // Buscar tarifa según especialidad de la consulta
        // TODO: Obtener especialidadId de la consulta
        // Por ahora, usamos una tarifa por defecto
        var tarifa = await _tarifaEspecialidadRepository.ObtenerTodosAsync();
        var tarifaBase = tarifa.FirstOrDefault() ?? new TarifaEspecialidad { MontoBase = 50, Descripcion = "Tarifa por defecto" };

        // Agregar automáticamente ítem tipo ConsultaBase
        await AgregarItemAsync(cuenta.Id, "Consulta Médica", tarifaBase.MontoBase, TipoItem.ConsultaBase);

        return await GetCuentaDtoAsync(cuenta.Id);
    }

    public async Task AgregarItemAsync(int cuentaId, string concepto, decimal monto, TipoItem tipo)
    {
        var cuenta = await _cuentaVisitaRepository.GetConItemsAsync(cuentaId);
        if (cuenta == null)
        {
            throw new ArgumentException("Cuenta no encontrada");
        }

        if (cuenta.Estado != EstadoCuentaVisita.Abierta)
        {
            throw new InvalidOperationException("Solo se pueden agregar ítems a cuentas abiertas");
        }

        var item = new ItemCuentaVisita
        {
            CuentaVisitaId = cuentaId,
            Concepto = concepto,
            Monto = monto,
            Tipo = (TipoItemCuenta)tipo
        };

        // Aquí debería haber un repositorio para ItemCuentaVisita
        // Por ahora, actualizamos el total directamente
        cuenta.Total += monto;
        await _cuentaVisitaRepository.ActualizarAsync(cuenta);
    }

    public async Task<ReciboPagoDto> RegistrarCobroAsync(int cuentaId, string metodoPago)
    {
        var cuenta = await _cuentaVisitaRepository.GetConItemsAsync(cuentaId);
        if (cuenta == null)
        {
            throw new ArgumentException("Cuenta no encontrada");
        }

        if (cuenta.Estado != EstadoCuentaVisita.Abierta)
        {
            throw new InvalidOperationException("La cuenta ya está cerrada");
        }

        if (cuenta.Total <= 0)
        {
            throw new InvalidOperationException("El total de la cuenta debe ser mayor a 0");
        }

        // Generar número de recibo correlativo
        var hoy = DateTime.Now;
        var prefijo = $"RC-{hoy:yyyyMMdd}";
        
        // Obtener el último número del día
        var facturasHoy = await _facturaRepository.ObtenerTodosAsync();
        var ultimoNumero = facturasHoy
            .Where(f => f.FechaEmision.Date == hoy.Date && f.NroFactura.StartsWith(prefijo))
            .Select(f => f.NroFactura)
            .DefaultIfEmpty($"{prefijo}-0000")
            .Select(n => int.Parse(n.Split('-').Last()))
            .Max();
        
        var nuevoNumero = (ultimoNumero + 1).ToString("D4");
        var numeroRecibo = $"{prefijo}-{nuevoNumero}";

        // Obtener consulta para datos del recibo
        var consulta = await _consultaRepository.ObtenerPorIdAsync(cuenta.ConsultaId);

        // Crear factura
        var factura = new Factura
        {
            ConsultaId = cuenta.ConsultaId,
            UsuarioId = 1, // TODO: Obtener del contexto
            MetodoPagoId = 1, // TODO: Obtener ID del método de pago
            RazonSocial = "Paciente", // TODO: Obtener datos reales
            NitCi = "N/A", // TODO: Obtener datos reales
            MontoSubtotal = cuenta.Total,
            MontoDescuento = 0,
            MontoTotal = cuenta.Total,
            NroFactura = numeroRecibo,
            FechaEmision = DateTime.Now,
            Estado = "Pagada"
        };

        await _facturaRepository.CrearAsync(factura);

        // Actualizar estado de la cuenta
        cuenta.Estado = EstadoCuentaVisita.Pagada;
        cuenta.FechaCierre = DateTime.Now;
        await _cuentaVisitaRepository.ActualizarAsync(cuenta);

        // Retornar recibo
        return new ReciboPagoDto
        {
            NumeroRecibo = numeroRecibo,
            Fecha = DateTime.Now,
            PacienteNombre = "Paciente", // TODO: Obtener nombre real
            MedicoNombre = "Médico", // TODO: Obtener nombre real
            Items = cuenta.Items.Select(i => new ItemCuentaDto
            {
                Concepto = i.Concepto,
                Monto = i.Monto,
                Tipo = i.Tipo.ToString()
            }).ToList(),
            Total = cuenta.Total,
            MetodoPago = metodoPago
        };
    }

    public async Task<CuentaVisitaDto> GetCuentaByConsultaAsync(int consultaId)
    {
        var cuenta = await _cuentaVisitaRepository.GetByConsultaIdAsync(consultaId);
        if (cuenta == null)
        {
            throw new ArgumentException("No se encontró cuenta para esta consulta");
        }

        return await GetCuentaDtoAsync(cuenta.Id);
    }

    private async Task<CuentaVisitaDto> GetCuentaDtoAsync(int cuentaId)
    {
        var cuenta = await _cuentaVisitaRepository.GetConItemsAsync(cuentaId);
        if (cuenta == null)
        {
            throw new ArgumentException("Cuenta no encontrada");
        }

        return new CuentaVisitaDto
        {
            CuentaId = cuenta.Id,
            PacienteNombre = "Paciente", // TODO: Obtener nombre real
            Estado = cuenta.Estado.ToString(),
            Items = cuenta.Items.Select(i => new ItemCuentaDto
            {
                Concepto = i.Concepto,
                Monto = i.Monto,
                Tipo = i.Tipo.ToString()
            }).ToList(),
            Total = cuenta.Total
        };
    }
}
