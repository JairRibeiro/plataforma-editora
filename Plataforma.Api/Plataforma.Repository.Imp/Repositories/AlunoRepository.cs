using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Repository.Imp.Context;
using Plataforma.Repository.Imp.Repositories.Base;

namespace Plataforma.Repository.Imp.Repositories;

/// <summary>
/// Repositório para operações de persistência de alunos
/// </summary>
/// <param name="context">Contexto do banco de dados</param>
public class AlunoRepository(PlataformaDbContext context) : RepositoryBase<Aluno>(context), IAlunoRepository
{
}
