namespace EmpleadosApi.DTOs;

public class CrearEmpleadoDto
{
    public string Nombre { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
    public string Puesto { get; set; } = null!;
    public double Sueldo { get; set; }
    public int CiudadId { get; set; }
    public List<int> DepartamentoIds { get; set; } = new();
}

public class ActualizarEmpleadoDto
{
    public string Nombre { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
    public string Puesto { get; set; } = null!;
    public double Sueldo { get; set; }
    public int CiudadId { get; set; }
}