using ControlePlus.Models;
using ControlePlus.Services.Common;

namespace ControlePlus.Services.Produtos
{
    public interface IProdutoService
    {
        Task<List<Produto>> List();

        Task<List<Produto>> Search(string termo);

        Task<Produto?> GetById(int id);

        Task<Result<Produto>> Create(Produto produto);

        Task<Result<Produto>> Update(Produto produto);

        Task<Result> Delete(int id);
    }
}
