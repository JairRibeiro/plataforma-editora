using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories.Base;

namespace Plataforma.Repository.IRepositories;

/// <summary>
/// Interface de repositório para operações de persistência de escolas
/// </summary>
public interface IEscolaRepository : IRepositoryBase<Escola>
{
    /// <summary>
    /// Obtém uma escola com todos os seus alunos e parcelas carregadas
    /// </summary>
    /// <param name="id">ID da escola</param>
    /// <returns>Escola com relacionamentos carregados ou null se não existir</returns>
    Task<Escola?> ConsultarMensalidadesPorEscola(int id);
}
