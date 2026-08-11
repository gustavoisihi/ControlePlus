namespace ControlePlus.Models.Dtos;

public class DashboardData
{
    public int TotalProdutosAtivos { get; set; }

    public int TotalClientesAtivos { get; set; }

    public int TotalPedidosConfirmados { get; set; }

    public decimal FaturamentoTotal { get; set; }

    public List<Produto> ProdutosEstoqueBaixo { get; set; } = new();

    public List<Pedido> UltimosPedidos { get; set; } = new();

    public List<ProdutoMaisVendidoDto> ProdutosMaisVendidos { get; set; } = new();
}

public class ProdutoMaisVendidoDto
{
    public int ProdutoId { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public int QuantidadeVendida { get; set; }
}