using Microsoft.AspNetCore.Mvc;
using Plataforma.Entity.DTOs;
using Plataforma.Service.IServices;
using Plataforma.Shared.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace Plataforma.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de alunos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AlunoController(IAlunoService alunoService) : ControllerBase
{
    private readonly IAlunoService _alunoService = alunoService;
    private const int MinTermoBuscaLength = 2;

    /// <summary>
    /// Lista todos os alunos cadastrados
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado para visualizar todos os alunos cadastrados no sistema.
    /// 
    /// Retorna informações básicas de cada aluno incluindo:
    /// - Nome completo
    /// - CPF
    /// - Email
    /// - Escola onde está matriculado
    /// </remarks>
    /// <returns>Lista de alunos</returns>
    /// <response code="200">Lista de alunos retornada com sucesso</response>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Lista todos os alunos",
        Description = "Retorna uma lista com todos os alunos cadastrados no sistema",
        OperationId = "GetAllAlunos",
        Tags = new[] { "Alunos" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Alunos listados com sucesso", typeof(ApiResponse<List<AlunoDto>>))]
    [ProducesResponseType(typeof(ApiResponse<List<AlunoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<AlunoDto>>>> ConsultarAlunos()
    {
        var alunos = await _alunoService.ConsultarAlunos();

        return Ok(ApiResponse<List<AlunoDto>>.SuccessResponse(alunos, "Alunos listados com sucesso"));
    }

    /// <summary>
    /// Lista todos os alunos cadastrados com paginação
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado para visualizar todos os alunos cadastrados no sistema com paginação.
    /// 
    /// Retorna informações básicas de cada aluno incluindo:
    /// - Nome completo
    /// - CPF
    /// - Email
    /// - Escola onde está matriculado
    /// 
    /// **Parâmetros de paginação:**
    /// - **PageNumber**: Número da página (padrão: 1)
    /// - **PageSize**: Itens por página (padrão: 10, máximo: 100)
    /// 
    /// **Exemplo de uso:**
    /// ```
    /// GET /api/aluno/paginado?PageNumber=1&amp;PageSize=10
    /// ```
    /// </remarks>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Lista paginada de alunos</returns>
    /// <response code="200">Alunos listados com sucesso</response>
    /// <response code="400">Parâmetros de paginação inválidos</response>
    [HttpGet("paginado")]
    [SwaggerOperation(
        Summary = "Lista alunos com paginação",
        Description = "Retorna uma lista paginada com os alunos cadastrados no sistema",
        OperationId = "GetAlunosPaginado",
        Tags = new[] { "Alunos" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Alunos listados com sucesso", typeof(ApiResponse<PagedResult<AlunoDto>>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Parâmetros de paginação inválidos")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AlunoDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PagedResult<AlunoDto>>>> ConsultarAlunosPaginado(
        [FromQuery] PaginationParameters paginationParameters)
    {
        var alunosPaginados = await _alunoService.ConsultarAlunosPaginado(paginationParameters);

        return Ok(ApiResponse<PagedResult<AlunoDto>>.SuccessResponse(
            alunosPaginados, 
            $"Alunos listados com sucesso - Página {paginationParameters.PageNumber}"));
    }

    /// <summary>
    /// Busca alunos por nome (autocomplete)
    /// </summary>
    /// <remarks>
    /// Endpoint utilizado para buscar alunos pelo nome (útil para autocomplete).
    /// 
    /// **Validações:**
    /// - O termo de busca deve ter pelo menos 2 caracteres
    /// - Retorna no máximo 10 resultados
    /// - Resultados ordenados alfabeticamente
    /// 
    /// **Exemplo de uso:**
    /// ```
    /// GET /api/aluno/buscar?termo=João
    /// ```
    /// </remarks>
    /// <param name="termo">Termo de busca (mínimo 2 caracteres)</param>
    /// <returns>Lista de alunos que correspondem ao termo de busca</returns>
    /// <response code="200">Busca realizada com sucesso</response>
    [HttpGet("buscar")]
    [SwaggerOperation(
        Summary = "Busca alunos por nome",
        Description = "Busca alunos cujo nome contenha o termo informado (máximo 10 resultados)",
        OperationId = "BuscarAlunosPorNome",
        Tags = new[] { "Alunos" }
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Busca realizada com sucesso", typeof(ApiResponse<List<AlunoDto>>))]
    [ProducesResponseType(typeof(ApiResponse<List<AlunoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<AlunoDto>>>> BuscarPorNome([FromQuery] string termo)
    {
        if (string.IsNullOrWhiteSpace(termo) || termo.Length < MinTermoBuscaLength)
        {
            return Ok(ApiResponse<List<AlunoDto>>.SuccessResponse(
                new List<AlunoDto>(),
                $"Informe pelo menos {MinTermoBuscaLength} caracteres para realizar a busca"));
        }

        var alunos = await _alunoService.BuscarPorNome(termo);

        return Ok(ApiResponse<List<AlunoDto>>.SuccessResponse(alunos, "Busca realizada com sucesso"));
    }
}
