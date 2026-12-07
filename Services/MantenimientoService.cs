using AD02Mantenimientos.Data;
using AD02Mantenimientos.Models;

namespace AD02Mantenimientos.Services;

public class MantenimientoService
{
    private readonly IMantenimientoRepository _repositorio;
    private static readonly string[] Estados = ["Pendiente", "En proceso", "Finalizado"];

    public MantenimientoService(IMantenimientoRepository repositorio) => _repositorio = repositorio;

    public Task<List<Mantenimiento>> ObtenerTodos() => _repositorio.ObtenerTodos();
    public Task<Mantenimiento?> ObtenerPorId(int id) => _repositorio.ObtenerPorId(id);
    public Task<List<OpcionCatalogo>> ObtenerVehiculos() => _repositorio.ObtenerVehiculos();
    public Task<List<OpcionCatalogo>> ObtenerTipos() => _repositorio.ObtenerTipos();

    public async Task<string?> Validar(Mantenimiento m)
    {
        if (!await _repositorio.ExisteVehiculo(m.IdVehiculo)) return "El vehículo seleccionado no existe.";
        if (!await _repositorio.ExisteTipo(m.IdTipoMantenimiento)) return "El tipo seleccionado no existe.";
        if (!Estados.Contains(m.Estado)) return "El estado seleccionado no es válido.";
        if (m.Fecha == default) return "La fecha es obligatoria.";
        if (m.Hora is null) return "La hora es obligatoria.";
        if (m.Hora.Value < TimeSpan.Zero || m.Hora.Value >= TimeSpan.FromDays(1)) return "La hora debe estar entre 00:00 y 23:59.";
        if (m.Kilometraje < 0) return "El kilometraje no puede ser negativo.";
        return null;
    }

    public Task Crear(Mantenimiento m) => _repositorio.Crear(m);
    public Task Actualizar(Mantenimiento m) => _repositorio.Actualizar(m);
    public Task Eliminar(int id) => _repositorio.Eliminar(id);
}
