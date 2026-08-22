namespace EmpleadosApi.Models;

public class Ciudad
{
    public int CiudadId { get; set; }
    public string Nombre { get; set; } = null!;

    public List<Empleado> Empleados { get; set; } = new();
}