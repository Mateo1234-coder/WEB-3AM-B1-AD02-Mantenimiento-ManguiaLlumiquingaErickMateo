using System.Data;
using AD02Mantenimientos.Models;
using Microsoft.Data.SqlClient;

namespace AD02Mantenimientos.Data;

public class MantenimientoRepository : IMantenimientoRepository
{
    private readonly string _conexion;

    public MantenimientoRepository(IConfiguration configuracion)
    {
        _conexion = configuracion.GetConnectionString("TallerDb")!;
    }

    public async Task<List<Mantenimiento>> ObtenerTodos()
    {
        const string sql = "SELECT m.Id,m.IdVehiculo,m.IdTipoMantenimiento,m.Fecha,m.Hora,m.Kilometraje,m.Estado,m.Observaciones,v.Placa,t.Nombre AS TipoMantenimiento FROM Mantenimientos m JOIN Vehiculos v ON v.Id=m.IdVehiculo JOIN TiposMantenimiento t ON t.Id=m.IdTipoMantenimiento ORDER BY m.Fecha DESC,m.Hora DESC";
        var lista = new List<Mantenimiento>();
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand(sql, conexion);
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync()) lista.Add(LeerMantenimiento(lector));
        return lista;
    }

    public async Task<Mantenimiento?> ObtenerPorId(int id)
    {
        const string sql = "SELECT m.Id,m.IdVehiculo,m.IdTipoMantenimiento,m.Fecha,m.Hora,m.Kilometraje,m.Estado,m.Observaciones,v.Placa,t.Nombre AS TipoMantenimiento FROM Mantenimientos m JOIN Vehiculos v ON v.Id=m.IdVehiculo JOIN TiposMantenimiento t ON t.Id=m.IdTipoMantenimiento WHERE m.Id=@Id";
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        return await lector.ReadAsync() ? LeerMantenimiento(lector) : null;
    }

    public Task<List<OpcionCatalogo>> ObtenerVehiculos() => ObtenerOpciones("SELECT Id, Placa AS Nombre FROM Vehiculos ORDER BY Placa");
    public Task<List<OpcionCatalogo>> ObtenerTipos() => ObtenerOpciones("SELECT Id, Nombre FROM TiposMantenimiento ORDER BY Nombre");

    private async Task<List<OpcionCatalogo>> ObtenerOpciones(string sql)
    {
        var lista = new List<OpcionCatalogo>();
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand(sql, conexion);
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync()) lista.Add(new OpcionCatalogo { Id = lector.GetInt32(0), Nombre = lector.GetString(1) });
        return lista;
    }

    public Task<bool> ExisteVehiculo(int id) => Existe("SELECT COUNT(1) FROM Vehiculos WHERE Id=@Id", id);
    public Task<bool> ExisteTipo(int id) => Existe("SELECT COUNT(1) FROM TiposMantenimiento WHERE Id=@Id", id);

    private async Task<bool> Existe(string sql, int id)
    {
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await conexion.OpenAsync();
        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(resultado) > 0;
    }

    public async Task Crear(Mantenimiento m)
    {
        const string sql = "INSERT INTO Mantenimientos (IdVehiculo,IdTipoMantenimiento,Fecha,Hora,Kilometraje,Estado,Observaciones) VALUES (@Vehiculo,@Tipo,@Fecha,@Hora,@Kilometraje,@Estado,@Observaciones)";
        await EjecutarGuardado(sql, m);
    }

    public async Task Actualizar(Mantenimiento m)
    {
        const string sql = "UPDATE Mantenimientos SET IdVehiculo=@Vehiculo,IdTipoMantenimiento=@Tipo,Fecha=@Fecha,Hora=@Hora,Kilometraje=@Kilometraje,Estado=@Estado,Observaciones=@Observaciones WHERE Id=@Id";
        await EjecutarGuardado(sql, m);
    }

    private async Task EjecutarGuardado(string sql, Mantenimiento m)
    {
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Vehiculo", SqlDbType.Int).Value = m.IdVehiculo;
        comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = m.IdTipoMantenimiento;
        comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
        comando.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora!.Value;
        comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = m.Estado;
        comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value = (object?)m.Observaciones ?? DBNull.Value;
        if (m.Id > 0) comando.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public async Task Eliminar(int id)
    {
        await using var conexion = new SqlConnection(_conexion);
        await using var comando = new SqlCommand("DELETE FROM Mantenimientos WHERE Id=@Id", conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    private static Mantenimiento LeerMantenimiento(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0), IdVehiculo = lector.GetInt32(1), IdTipoMantenimiento = lector.GetInt32(2),
        Fecha = lector.GetDateTime(3), Hora = lector.GetTimeSpan(4), Kilometraje = lector.GetInt32(5),
        Estado = lector.GetString(6), Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7),
        Placa = lector.GetString(8), TipoMantenimiento = lector.GetString(9)
    };
}
