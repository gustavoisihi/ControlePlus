namespace ControlePlus.Services.Common;

// Validação de CPF e CNPJ com verificação de dígito verificador,
// seguindo o algoritmo oficial da Receita Federal.
public static class CpfCnpjValidator
{
    // Remove qualquer caractere que não seja dígito (pontos, barras, hífens).
    public static string RemoverFormatacao(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    // Valida um CPF ou CNPJ (com ou sem formatação), verificando os dígitos verificadores.
    public static bool EhValido(string documento)
    {
        var numeros = RemoverFormatacao(documento);

        return numeros.Length switch
        {
            11 => EhCpfValido(numeros),
            14 => EhCnpjValido(numeros),
            _ => false
        };
    }

    private static bool EhCpfValido(string cpf)
    {
        // Rejeita sequências repetidas (00000000000, 11111111111 etc.), que passariam
        // matematicamente no cálculo do dígito verificador mas não são CPFs válidos.
        if (cpf.Distinct().Count() == 1)
            return false;

        var digitos = cpf.Select(c => c - '0').ToArray();

        var primeiroDigito = CalcularDigitoVerificador(digitos.Take(9).ToArray());
        if (primeiroDigito != digitos[9])
            return false;

        var segundoDigito = CalcularDigitoVerificador(digitos.Take(10).ToArray());
        return segundoDigito == digitos[10];
    }

    private static bool EhCnpjValido(string cnpj)
    {
        if (cnpj.Distinct().Count() == 1)
            return false;

        var digitos = cnpj.Select(c => c - '0').ToArray();

        var pesosPrimeiroDigito = new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        var primeiroDigito = CalcularDigitoVerificadorCnpj(digitos.Take(12).ToArray(), pesosPrimeiroDigito);
        if (primeiroDigito != digitos[12])
            return false;

        var pesosSegundoDigito = new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        var segundoDigito = CalcularDigitoVerificadorCnpj(digitos.Take(13).ToArray(), pesosSegundoDigito);
        return segundoDigito == digitos[13];
    }

    // Cálculo do dígito verificador do CPF: multiplica cada dígito por um peso
    // decrescente (a partir de N+1 até 2), soma, e aplica módulo 11.
    private static int CalcularDigitoVerificador(int[] digitos)
    {
        var peso = digitos.Length + 1;
        var soma = 0;

        foreach (var digito in digitos)
        {
            soma += digito * peso;
            peso--;
        }

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static int CalcularDigitoVerificadorCnpj(int[] digitos, int[] pesos)
    {
        var soma = digitos.Select((digito, indice) => digito * pesos[indice]).Sum();

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}