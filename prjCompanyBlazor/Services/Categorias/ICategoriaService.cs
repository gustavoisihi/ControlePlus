using ControlePlus.Models;
using ControlePlus.Services.Common;

namespace ControlePlus.Services.Categorias
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> List();

        Task<List<Categoria>> Search(string termo);

        Task<Categoria?> GetById(int id);

        Task<Result<Categoria>> Create(Categoria categoria);

        Task<Result<Categoria>> Update(Categoria categoria);

        Task<Result> Delete(int id);
    }
}
