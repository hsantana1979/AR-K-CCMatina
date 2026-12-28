namespace AR_K.DAL.Models;

public class TipoVenta
{
    public int Id_TipoVenta { get; set; }
    public string Nombre_TipoVenta { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Estado { get; set; } = true;
}