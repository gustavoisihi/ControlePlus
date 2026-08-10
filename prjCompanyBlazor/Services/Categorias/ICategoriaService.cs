using ControlePlus.Models;
using ControlePlus.Services.Common;

namespace ControlePlus.Services.Categorias
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> Listar();

        Task<List<Categoria>> Pesquisar(string termo);

        Task<Categoria?> ObterPorId(int id);

        Task<Resultado<Categoria>> Cadastrar(Categoria categoria);

        Task<Resultado<Categoria>> Editar(Categoria categoria);

        Task<Resultado> ExcluirLogicamente(int id);
    }
}
