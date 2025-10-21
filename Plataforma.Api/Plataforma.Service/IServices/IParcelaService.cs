using Plataforma.Entity.DTOs;

namespace Plataforma.Service.IServices;

/// <summary>
/// Interface de serviço para operações de negócio relacionadas a parcelas
/// </summary>
public interface IParcelaService
{
    /// <summary>
    /// Obtém todas as parcelas de um aluno com resumo financeiro
    /// </summary>
    /// <param name="alunoId">ID do aluno</param>
    /// <returns>DTO com informações do aluno e suas parcelas</returns>
    /// <exception cref="ArgumentException">Quando alunoId é inválido</exception>
    /// <exception cref="InvalidOperationException">Quando o aluno não é encontrado</exception>
    Task<AlunoComParcelasDto> ConsultarParcelasPorAluno(int alunoId);

    /// <summary>
    /// Marca uma parcela como paga
    /// </summary>
    /// <param name="parcelaId">ID da parcela</param>
    /// <param name="request">Dados do pagamento</param>
    /// <returns>DTO da parcela atualizada</returns>
    /// <exception cref="ArgumentException">Quando parcelaId é inválido ou request é null</exception>
    /// <exception cref="InvalidOperationException">Quando a parcela não existe ou já está paga</exception>
    /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Quando as observações excedem o tamanho máximo</exception>
    Task<ParcelaDto> PagarParcela(int parcelaId, MarcarParcelaPagaRequest request);
}
