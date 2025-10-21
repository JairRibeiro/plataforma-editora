using Plataforma.Entity.Entities;

namespace Plataforma.Service.Imp.Helpers;

/// <summary>
/// Classe auxiliar para manipulação de status de parcelas
/// </summary>
public static class StatusParcelaHelper
{
    private const string StatusPagaTexto = "Paga";
    private const string StatusVencidaTexto = "Vencida";
    private const string StatusPendenteTexto = "Pendente";
    private const string StatusDesconhecidoTexto = "Desconhecido";

    /// <summary>
    /// Converte o enum StatusParcela para sua descrição textual
    /// </summary>
    /// <param name="status">Status da parcela (enum)</param>
    /// <returns>Descrição textual do status (Paga, Pendente ou Vencida)</returns>
    public static string ObterDescricao(StatusParcela status)
    {
        return status switch
        {
            StatusParcela.Paga => StatusPagaTexto,
            StatusParcela.Vencida => StatusVencidaTexto,
            StatusParcela.Pendente => StatusPendenteTexto,
            _ => StatusDesconhecidoTexto
        };
    }

    /// <summary>
    /// Verifica se um status textual representa uma parcela paga
    /// </summary>
    /// <param name="statusTexto">Status em formato texto</param>
    /// <returns>True se for "Paga", false caso contrário</returns>
    public static bool IsPaga(string statusTexto)
        => string.Equals(statusTexto, StatusPagaTexto, StringComparison.Ordinal);

    /// <summary>
    /// Converte uma string para o enum StatusParcela
    /// </summary>
    /// <param name="descricao">Descrição do status</param>
    /// <returns>Enum StatusParcela correspondente</returns>
    /// <exception cref="ArgumentException">Quando a descrição é inválida</exception>
    public static StatusParcela ObterEnum(string descricao)
    {
        return descricao?.ToLowerInvariant() switch
        {
            "paga" => StatusParcela.Paga,
            "vencida" => StatusParcela.Vencida,
            "pendente" => StatusParcela.Pendente,
            _ => throw new ArgumentException($"Status '{descricao}' é inválido", nameof(descricao))
        };
    }
}