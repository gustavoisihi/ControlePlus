using ControlePlus.Models;
using ControlePlus.Services.Common;

namespace ControlePlus.Services.Clientes
{
    public interface IClienteService
    {
        Task<List<Cliente>> List();

        Task<List<Cliente>> Search(string termo);

        Task<Cliente?> GetById(int id);

        Task<Result<Cliente>> Create(Cliente cliente);

        Task<Result<Cliente>> Update(Cliente cliente);

        Task<Result> Delete(int id);
    }
}
