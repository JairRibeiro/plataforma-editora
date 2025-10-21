using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories.Base;

namespace Plataforma.Repository.IRepositories;

/// <summary>
/// Interface de repositório para operações de persistência de parcelas
/// </summary>
public interface IParcelaRepository : IRepositoryBase<Parcela>
{
    /// <summary>
    /// Obtém todas as parcelas de um aluno específico
    /// </summary>
    /// <param name="alunoId">ID do aluno</param>
    /// <returns>Lista de parcelas do aluno com dados do aluno carregados</returns>
    Task<List<Parcela>> ConsultarParcelasPorAluno(int alunoId);

    /// <summary>
    /// Obtém uma parcela específica por ID
    /// </summary>
    /// <param name="id">ID da parcela</param>
    /// <returns>Parcela encontrada ou null se não existir</returns>
    Task<Parcela?> ObterParcela(int id);
}
