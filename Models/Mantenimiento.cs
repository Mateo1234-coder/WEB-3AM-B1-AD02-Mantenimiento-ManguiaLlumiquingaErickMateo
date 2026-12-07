using System.ComponentModel.DataAnnotations;

namespace AD02Mantenimientos.Models;

public class Mantenimiento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona un vehículo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un vehículo.")]
    public int IdVehiculo { get; set; }

    [Required(ErrorMessage = "Selecciona el tipo de mantenimiento.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona el tipo de mantenimiento.")]
    public int IdTipoMantenimiento { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La hora es obligatoria.")]
    [DataType(DataType.Time)]
    public TimeSpan? Hora { get; set; } = new(9, 0, 0);

    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje debe ser cero o mayor.")]
    public int Kilometraje { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = "Pendiente";

    [StringLength(500, ErrorMessage = "Usa máximo 500 caracteres.")]
    public string? Observaciones { get; set; }

    public string Placa { get; set; } = "";
    public string TipoMantenimiento { get; set; } = "";
}

public class OpcionCatalogo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class MantenimientoFormulario
{
    public Mantenimiento Mantenimiento { get; set; } = new();
    public List<OpcionCatalogo> Vehiculos { get; set; } = [];
    public List<OpcionCatalogo> Tipos { get; set; } = [];
}
