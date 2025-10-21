using Microsoft.EntityFrameworkCore;
using Plataforma.Entity.Entities;
using Plataforma.Repository.Imp.Context;
using Plataforma.Repository.Imp.Repositories.Base;
using Plataforma.Repository.IRepositories;

namespace Plataforma.Repository.Imp.Repositories;

/// <summary>
/// Repositório para operações de persistência de escolas
/// </summary>
/// <param name="context">Contexto do banco de dados</param>
public class EscolaRepository(PlataformaDbContext context) : RepositoryBase<Escola>(context), IEscolaRepository
{
    /// <summary>
    /// Obtém uma escola com todos os seus alunos e parcelas carregadas via Include
    /// </summary>
    /// <param name="id">ID da escola</param>
    /// <returns>Escola com relacionamentos carregados (Alunos ? Parcelas) ou null se não encontrada</returns>
    public async Task<Escola?> ConsultarMensalidadesPorEscola(int id)
    {
        return await Entity
            .Include(e => e.Alunos)
            .ThenInclude(a => a.Parcelas)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}
