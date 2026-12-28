namespace AR_K.DAL.Models;

public class Categoria
{
    public int Id_Categoria { get; set; }
    public string Nombre_Categoria { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Estado { get; set; } = true;
}