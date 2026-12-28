namespace AR_K.DAL.Models;

public class Gasto
{
    public int Cod_Gasto { get; set; }
    public int Id_Categoria { get; set; }
    public string? Nombre_Categoria { get; set; }
    public int? Cod_Proyecto { get; set; }
    public string? Nombre_Proyecto { get; set; }
    public int? Id_TipoVenta { get; set; }
    public string? Nombre_TipoVenta { get; set; }
    public string? Detalle { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public decimal Monto { get; set; }

    // Datos de auditoría para TB_Bitacora
    public string Cedula_Usuario { get; set; } = "700000000";
    public string? Direccion_IP { get; set; }
}
