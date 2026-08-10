namespace ControlePlus.Services.Common;

/// <summary>
/// Representa o resultado de uma operação de negócio que retorna um dado (Dados)
/// quando a operação é bem-sucedida.
/// </summary>
public class Result<T> : Result
{
    public T? Dados { get; }

    private Result(bool sucesso, string? mensagem, T? dados)
        : base(sucesso, mensagem)
    {
        Dados = dados;
    }

    public static Result<T> Ok(T dados) => new(true, null, dados);

    public static new Result<T> Falha(string mensagem) => new(false, mensagem, default);
}