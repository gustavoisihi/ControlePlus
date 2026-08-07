namespace ControlePlus.Services.Common;

/// <summary>
/// Representa o resultado de uma operação de negócio que retorna um dado (Dados)
/// quando a operação é bem-sucedida.
/// </summary>
public class Resultado<T> : Resultado
{
    public T? Dados { get; }

    private Resultado(bool sucesso, string? mensagem, T? dados)
        : base(sucesso, mensagem)
    {
        Dados = dados;
    }

    public static Resultado<T> Ok(T dados) => new(true, null, dados);

    public static new Resultado<T> Falha(string mensagem) => new(false, mensagem, default);
}