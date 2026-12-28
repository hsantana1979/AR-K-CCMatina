namespace AR_K.DAL.Models;

public class Proyecto
{
    public int Cod_Proyecto { get; set; }
    public string Nombre_Proyecto { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Saldo_Actual { get; set; }
    public bool Estado { get; set; } = true;
}