using ControlePlus.Models;
using ControlePlus.Models.Requests;
using ControlePlus.Services.Common;

namespace ControlePlus.Services.Pedidos
{
    public interface IPedidoService
    {
        Task<List<Pedido>> List();

        Task<List<Pedido>> Search(string termo);

        Task<Pedido?> GetById(int id);

        Task<Result<Pedido>> Create(CriarPedidoRequest request);

        Task<Result> Cancel(int id);
    }
}
