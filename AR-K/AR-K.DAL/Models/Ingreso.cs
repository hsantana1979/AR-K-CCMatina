namespace AR_K.DAL.Models;

public class Ingreso
{
    public int Cod_Ingreso { get; set; }
    public string? Cedula_Miembro { get; set; }
    public string? Nombre_Miembro { get; set; }
    public int? Cod_Proyecto { get; set; }
    public string? Nombre_Proyecto { get; set; }
    public int? Id_TipoVenta { get; set; }
    public string? Nombre_TipoVenta { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public decimal Monto { get; set; }
    public string Tipo_Ingreso { get; set; } = string.Empty; // Diezmo, Ofrenda, Proyecto, Venta
    public string? Detalle { get; set; }

    // Datos de auditoría para TB_Bitacora
    public string Cedula_Usuario { get; set; } = "700000000";
    public string? Direccion_IP { get; set; }
}