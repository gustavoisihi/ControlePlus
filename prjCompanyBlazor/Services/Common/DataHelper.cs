namespace ControlePlus.Services.Common;

// Utilitário para conversão de datas entre UTC (armazenado no banco) e horário de Brasília
// (exibido na interface).
public static class DataHelper
{
    private static readonly TimeZoneInfo FusoBrasilia =
        TimeZoneInfo.FindSystemTimeZoneById(OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo");

    // Converte um DateTime UTC (vindo do banco) para o horário de Brasília, para exibição.
    public static DateTime ParaHorarioBrasilia(DateTime dataUtc)
    {
        var dataUtcCorrigida = dataUtc.Kind == DateTimeKind.Utc
            ? dataUtc
            : DateTime.SpecifyKind(dataUtc, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(dataUtcCorrigida, FusoBrasilia);
    }
}