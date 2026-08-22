namespace EmpleadosApi.Models;

public class Departamento
{
    public int DepartamentoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;

    public List<EmpleadoDepartamento> EmpleadoDepartamentos { get; set; } = new();
}