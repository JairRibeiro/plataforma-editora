using Microsoft.EntityFrameworkCore;
using Plataforma.Entity.Entities;
using Plataforma.Repository.Imp.Context;
using Plataforma.Repository.Imp.Repositories.Base;
using Plataforma.Repository.IRepositories;

namespace Plataforma.Repository.Imp.Repositories;

/// <summary>
/// Repositório para operações de persistência de parcelas
/// </summary>
/// <param name="context">Contexto do banco de dados</param>
public class ParcelaRepository(PlataformaDbContext context) : RepositoryBase<Parcela>(context), IParcelaRepository
{
    /// <summary>
    /// Obtém todas as parcelas de um aluno específico ordenadas por número
    /// </summary>
    /// <param name="alunoId">ID do aluno</param>
    /// <returns>Lista de parcelas com dados do aluno carregados via Include</returns>
    public async Task<List<Parcela>> ConsultarParcelasPorAluno(int alunoId)
    {
        return await Entity
            .Include(p => p.Aluno)
            .Where(p => p.AlunoId == alunoId)
            .OrderBy(p => p.NumeroParcela)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém uma parcela específica por ID
    /// </summary>
    /// <param name="id">ID da parcela</param>
    /// <returns>Parcela com dados do aluno carregados ou null se não encontrada</returns>
    public async Task<Parcela?> ObterParcela(int id)
    {
        return await Entity
            .Include(p => p.Aluno)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
