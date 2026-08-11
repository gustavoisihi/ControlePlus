using System.ComponentModel.DataAnnotations;

namespace ControlePlus.Models;

public enum StatusPedido
{
    Confirmado = 1,
    Cancelado = 2
}

public class Pedido
{
    public int Id { get; set; }

    public DateTime Data { get; set; }

    public decimal ValorTotal { get; set; }

    public StatusPedido Status { get; set; } = StatusPedido.Confirmado;

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAlteracao { get; set; }

    [Required(ErrorMessage = "O cliente é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
}