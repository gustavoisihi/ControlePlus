using System.ComponentModel.DataAnnotations;

namespace ControlePlus.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    // Armazenado somente com números (sem máscara).
    // Formatação de exibição (CPF: 000.000.000-00 / CNPJ: 00.000.000/0000-00)
    // deve ser feita na camada de apresentação.
    [Required(ErrorMessage = "O CPF/CNPJ é obrigatório.")]
    public string CpfCnpj { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string? Email { get; set; }

    public string? Telefone { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAlteracao { get; set; }

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}