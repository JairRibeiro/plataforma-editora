using Microsoft.AspNetCore.Mvc;
using Plataforma.Entity.DTOs;
using Plataforma.Service.IServices;
using Plataforma.Shared.DTOs;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace Plataforma.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de escolas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EscolaController(IEscolaService escolaService) : ControllerBase
{
    private readonly IEscolaService _escolaService = escolaService;

    /// <summary>
    /// Lista todas as escolas cadastradas
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado pelo **administrador da editora** para visualizar todas as escolas cadastradas no sistema.
    /// 
    /// Retorna informações básicas de cada escola incluindo:
    /// - Nome
    /// - CNPJ
    /// - Endereço
    /// - Telefone
    /// - Data de cadastro
    /// </remarks>
    /// <returns>Lista de escolas</returns>
    /// <response code="200">Lista de escolas retornada com sucesso</response>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Lista todas as escolas",
        Description = "Retorna uma lista com todas as escolas cadastradas no sistema",
        OperationId = "GetAllEscolas",
        Tags = new[] { "Escolas" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Escolas listadas com sucesso", typeof(ApiResponse<List<EscolaDto>>))]
    [ProducesResponseType(typeof(ApiResponse<List<EscolaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<EscolaDto>>>> ConsultarEscolas()
    {
        var escolas = await _escolaService.ConsultarEscolas();

        return Ok(ApiResponse<List<EscolaDto>>.SuccessResponse(escolas, "Escolas listadas com sucesso"));
    }

    /// <summary>
    /// Lista todas as escolas cadastradas com paginação
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado pelo **administrador da editora** para visualizar todas as escolas cadastradas no sistema com paginação.
    /// 
    /// Retorna informações básicas de cada escola incluindo:
    /// - Nome
    /// - CNPJ
    /// - Endereço
    /// - Telefone
    /// - Data de cadastro
    /// 
    /// **Parâmetros de paginação:**
    /// - **PageNumber**: Número da página (padrão: 1)
    /// - **PageSize**: Itens por página (padrão: 10, máximo: 100)
    /// 
    /// **Exemplo de uso:**
    /// ```
    /// GET /api/escola/paginado?PageNumber=1&amp;PageSize=10
    /// ```
    /// </remarks>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Lista paginada de escolas</returns>
    /// <response code="200">Escolas listadas com sucesso</response>
    /// <response code="400">Parâmetros de paginação inválidos</response>
    [HttpGet("paginado")]
    [SwaggerOperation(
        Summary = "Lista escolas com paginação",
        Description = "Retorna uma lista paginada com as escolas cadastradas no sistema",
        OperationId = "GetEscolasPaginado",
        Tags = new[] { "Escolas" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Escolas listadas com sucesso", typeof(ApiResponse<PagedResult<EscolaDto>>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Parâmetros de paginação inválidos")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EscolaDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PagedResult<EscolaDto>>>> ConsultarEscolasPaginado(
        [FromQuery] PaginationParameters paginationParameters)
    {
        var escolasPaginadas = await _escolaService.ConsultarEscolasPaginado(paginationParameters);

        return Ok(ApiResponse<PagedResult<EscolaDto>>.SuccessResponse(
            escolasPaginadas, 
            $"Escolas listadas com sucesso - Página {paginationParameters.PageNumber}"));
    }

    /// <summary>
    /// Obtém detalhes de uma escola com suas mensalidades (pagas e pendentes)
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado pelo **administrador da editora** para visualizar os detalhes financeiros de uma escola específica.
    /// 
    /// Retorna:
    /// - Informações da escola
    /// - Total pago (soma de todas as parcelas pagas)
    /// - Total pendente (soma de todas as parcelas pendentes/vencidas)
    /// - Total geral
    /// - Quantidade de parcelas pagas e pendentes
    /// - Lista detalhada de todas as parcelas de todos os alunos
    /// 
    /// **Exemplo de uso:**
    /// ```
    /// GET /api/escola/1/mensalidades
    /// ```
    /// </remarks>
    /// <param name="escolaId">ID da escola</param>
    /// <returns>Detalhes da escola com mensalidades</returns>
    /// <response code="200">Mensalidades obtidas com sucesso</response>
    /// <response code="400">ID inválido fornecido</response>
    /// <response code="404">Escola não encontrada</response>
    [HttpGet("{escolaId}/mensalidades")]
    [SwaggerOperation(
        Summary = "Obtém mensalidades de uma escola",
        Description = "Retorna o resumo financeiro de uma escola específica incluindo todas as parcelas de seus alunos",
        OperationId = "GetEscolaMensalidades",
        Tags = new[] { "Escolas" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Mensalidades obtidas com sucesso", typeof(ApiResponse<EscolaComMensalidadesDto>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "ID inválido")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Escola não encontrada")]
    [ProducesResponseType(typeof(ApiResponse<EscolaComMensalidadesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<EscolaComMensalidadesDto>>> ConsultarMensalidadesPorEscola(
        [FromRoute][Range(1, int.MaxValue, ErrorMessage = "ID da escola deve ser maior que zero")] int escolaId)
    {
        var escola = await _escolaService.ConsultarMensalidadesPorEscola(escolaId);

        return Ok(ApiResponse<EscolaComMensalidadesDto>.SuccessResponse(escola, "Mensalidades obtidas com sucesso"));
    }
}
