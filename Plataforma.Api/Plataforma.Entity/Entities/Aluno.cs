namespace Plataforma.Entity.Entities;

public class Aluno : IEntity
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public DateTime DataMatricula { get; set; }
    
    // Relacionamento com Escola
    public int EscolaId { get; set; }
    public Escola Escola { get; set; } = null!;
    
    // Relacionamento com Parcelas
    public ICollection<Parcela> Parcelas { get; set; } = [];
}
