using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class CategoriaService
{
    private readonly CategoriaRepository _categoriaRepository;

    public CategoriaService(CategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Task<List<Categoria>> ObtenerCategoriasAsync() => _categoriaRepository.ListarAsync();
    public Task<bool> CrearCategoriaAsync(Categoria categoria) => _categoriaRepository.InsertarAsync(categoria);
    public Task<bool> ActualizarCategoriaAsync(Categoria categoria) => _categoriaRepository.ActualizarAsync(categoria);
    public Task<bool> EliminarCategoriaAsync(int idCategoria) => _categoriaRepository.EliminarAsync(idCategoria);
}