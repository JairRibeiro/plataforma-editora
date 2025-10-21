namespace Plataforma.Entity.Entities;

public class Escola : IEntity
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    
    // Relacionamento com Alunos
    public ICollection<Aluno> Alunos { get; set; } = [];
}
