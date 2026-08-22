namespace EmpleadosApi.Models;

public class EmpleadoDepartamento
{
    public int EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }

    public int DepartamentoId { get; set; }
    public Departamento? Departamento { get; set; }
}