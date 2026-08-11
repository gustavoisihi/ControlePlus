namespace ControlePlus.Models.Requests
{
    public class CriarPedidoRequest
    {
        public int ClienteId { get; set; }

        public List<ItemPedidoRequest> Itens { get; set; } = new();
    }

    public class ItemPedidoRequest
    {
        public int ProdutoId { get; set; }

        public int Quantidade { get; set; }
    }
}
