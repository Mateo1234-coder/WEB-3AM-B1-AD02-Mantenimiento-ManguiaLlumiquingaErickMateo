using AD02Mantenimientos.Models;

namespace AD02Mantenimientos.Data;

public interface IMantenimientoRepository
{
    Task<List<Mantenimiento>> ObtenerTodos();
    Task<Mantenimiento?> ObtenerPorId(int id);
    Task<List<OpcionCatalogo>> ObtenerVehiculos();
    Task<List<OpcionCatalogo>> ObtenerTipos();
    Task<bool> ExisteVehiculo(int id);
    Task<bool> ExisteTipo(int id);
    Task Crear(Mantenimiento mantenimiento);
    Task Actualizar(Mantenimiento mantenimiento);
    Task Eliminar(int id);
}
