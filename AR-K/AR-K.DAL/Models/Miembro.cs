namespace AR_K.DAL.Models;

public class Miembro
{
    public string Cedula_Miembro { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public bool Estado { get; set; } = true;
}