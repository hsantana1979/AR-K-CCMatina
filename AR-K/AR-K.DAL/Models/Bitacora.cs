namespace AR_K.DAL.Models;

public class Bitacora
{
    public int Cod_Bit_Mov { get; set; }
    public string Cedula_Usuario { get; set; } = string.Empty;
    public string? Nombre_Usuario { get; set; }
    public DateTime Fecha_Mov { get; set; }
    public string? Accion { get; set; }
    public string? Tabla { get; set; }
    public string? Direccion_IP { get; set; }
    public string? Detalle { get; set; }
}