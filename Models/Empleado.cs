namespace EmpleadosApi.Models;

public class Empleado
{
    public int EmpleadoId { get; set; }
    public string Nombre { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
    public string Puesto { get; set; } = null!;
    public double Sueldo { get; set; }

    public int CiudadId { get; set; }
    public Ciudad? Ciudad { get; set; }

    public List<EmpleadoDepartamento> EmpleadoDepartamentos { get; set; } = new();
}