namespace ControlePlus.Services.Common;

// Representa o resultado de uma operação de negócio que não retorna dado adicional,
// apenas indica se a operação teve sucesso e, em caso de falha, a mensagem correspondente.
public class Result
{
    public bool Sucesso { get; }

    public string? Mensagem { get; }

    protected Result(bool sucesso, string? mensagem)
    {
        Sucesso = sucesso;
        Mensagem = mensagem;
    }

    public static Result Ok() => new(true, null);

    public static Result Falha(string mensagem) => new(false, mensagem);
}