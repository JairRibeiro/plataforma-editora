using Microsoft.AspNetCore.Mvc;
using Plataforma.Entity.DTOs;
using Plataforma.Service.IServices;
using Plataforma.Shared.Attributes;
using Plataforma.Shared.DTOs;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace Plataforma.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de parcelas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ParcelaController(IParcelaService parcelaService) : ControllerBase
{
    private readonly IParcelaService _parcelaService = parcelaService;

    /// <summary>
    /// Lista todas as parcelas de um aluno específico
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado pelo **responsável financeiro (aluno)** para visualizar suas próprias parcelas.
    /// 
    /// Retorna:
    /// - Informações do aluno (nome, CPF, email)
    /// - Total pago (soma de todas as parcelas pagas)
    /// - Total pendente (soma de todas as parcelas pendentes/vencidas)
    /// - Total geral
    /// - Quantidade de parcelas pagas e pendentes
    /// - Lista detalhada de todas as parcelas com status
    /// 
    /// **Status possíveis:**
    /// - **Paga**: Pagamento realizado e confirmado
    /// - **Pendente**: Aguardando pagamento
    /// - **Vencida**: Prazo de pagamento expirado
    /// 
    /// **Exemplo de uso:**
    /// ```
    /// GET /api/parcela/aluno/1
    /// ```
    /// </remarks>
    /// <param name="alunoId">ID do aluno</param>
    /// <returns>Parcelas do aluno</returns>
    /// <response code="200">Parcelas obtidas com sucesso</response>
    /// <response code="400">ID inválido fornecido</response>
    /// <response code="404">Aluno não encontrado</response>
    [HttpGet("aluno/{alunoId}")]
    [SwaggerOperation(
        Summary = "Lista parcelas de um aluno",
        Description = "Retorna todas as parcelas de um aluno específico com resumo financeiro completo",
        OperationId = "GetParcelasByAluno",
        Tags = new[] { "Parcelas" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Parcelas obtidas com sucesso", typeof(ApiResponse<AlunoComParcelasDto>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "ID inválido")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Aluno não encontrado")]
    [ProducesResponseType(typeof(ApiResponse<AlunoComParcelasDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AlunoComParcelasDto>>> ConsultarParcelasPorAluno(
        [FromRoute][Range(1, int.MaxValue, ErrorMessage = "ID do aluno deve ser maior que zero")] int alunoId)
    {
        var parcelas = await _parcelaService.ConsultarParcelasPorAluno(alunoId);

        return Ok(ApiResponse<AlunoComParcelasDto>.SuccessResponse(parcelas, "Parcelas obtidas com sucesso"));
    }

    /// <summary>
    /// Marca uma parcela como paga
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado pelo **responsável financeiro (aluno)** para registrar o pagamento de uma parcela.
    /// 
    /// **Validações:**
    /// - A parcela deve existir
    /// - A parcela não pode estar já marcada como paga
    /// - A data de pagamento é obrigatória (se não informada, usa a data atual)
    /// 
    /// **Campos opcionais:**
    /// - Observações: Pode incluir informações como forma de pagamento, comprovante, etc.
    /// 
    /// **Exemplo de uso:**
    /// ```json
    /// PATCH /api/parcela/6/marcar-paga
    /// {
    ///   "dataPagamento": "2024-01-15T14:30:00",
    ///   "observacoes": "Pagamento via PIX - Comprovante #123456"
    /// }
    /// ```
    /// 
    /// **Resposta de sucesso:**
    /// Retorna a parcela atualizada com status "Paga" e a data de pagamento registrada.
    /// </remarks>
    /// <param name="parcelaId">ID da parcela</param>
    /// <param name="request">Dados do pagamento (data e observações opcionais)</param>
    /// <returns>Parcela atualizada</returns>
    /// <response code="200">Parcela marcada como paga com sucesso</response>
    /// <response code="400">Dados inválidos ou parcela já paga</response>
    /// <response code="404">Parcela não encontrada</response>
    [HttpPatch("{parcelaId}/marcar-paga")]
    [SwaggerOperation(
        Summary = "Marca uma parcela como paga",
        Description = "Registra o pagamento de uma parcela específica com data e observações opcionais",
        OperationId = "MarcarParcelaPaga",
        Tags = new[] { "Parcelas" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Parcela marcada como paga com sucesso", typeof(ApiResponse<ParcelaDto>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Dados inválidos ou parcela já paga")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Parcela não encontrada")]
    [ProducesResponseType(typeof(ApiResponse<ParcelaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [TransactionRequired]
    public async Task<ActionResult<ApiResponse<ParcelaDto>>> PagarParcela(
        [FromRoute][Range(1, int.MaxValue, ErrorMessage = "ID da parcela deve ser maior que zero")] int parcelaId,
        [FromBody] MarcarParcelaPagaRequest request)
    {
        var parcela = await _parcelaService.PagarParcela(parcelaId, request);

        return Ok(ApiResponse<ParcelaDto>.SuccessResponse(parcela, "Parcela marcada como paga com sucesso"));
    }
}
