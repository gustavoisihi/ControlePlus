using System.ComponentModel.DataAnnotations.Schema;

namespace ControlePlus.Models;

public class PedidoItem
{
    public int Id { get; set; }

    public int Quantidade { get; set; }

    public decimal ValorUnitario { get; set; }

    public int PedidoId { get; set; }

    public Pedido? Pedido { get; set; }

    public int ProdutoId { get; set; }

    public Produto? Produto { get; set; }

    [NotMapped]
    public decimal ValorTotalItem => Quantidade * ValorUnitario;
}