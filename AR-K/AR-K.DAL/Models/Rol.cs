namespace AR_K.DAL.Models;

public class Rol
{
    public int Cod_Rol { get; set; }
    public string Nombre_Rol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Estado { get; set; }
}