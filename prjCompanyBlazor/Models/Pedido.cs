namespace ControlePlus.Models;

public class Pedido
{
    public int Id { get; set; }

    public DateTime Data { get; set; }

    public decimal ValorTotal { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAlteracao { get; set; }

    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
}