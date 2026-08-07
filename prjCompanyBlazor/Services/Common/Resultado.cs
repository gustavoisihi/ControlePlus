namespace ControlePlus.Services.Common;

/// <summary>
/// Representa o resultado de uma operação de negócio que não retorna dado adicional,
/// apenas indica se a operação teve sucesso e, em caso de falha, a mensagem correspondente.
/// </summary>
public class Resultado
{
    public bool Sucesso { get; }

    public string? Mensagem { get; }

    protected Resultado(bool sucesso, string? mensagem)
    {
        Sucesso = sucesso;
        Mensagem = mensagem;
    }

    public static Resultado Ok() => new(true, null);

    public static Resultado Falha(string mensagem) => new(false, mensagem);
}