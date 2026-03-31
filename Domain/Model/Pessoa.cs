namespace DotmimSync.Teste.Domain.Model;

public class Pessoa
{
    public int PessoaId { get; set; }
    public int cliente_id { get; set; }
    public Guid UUID { get; set; }
    public string? Nome { get; set; }
    public byte? ativo { get; set; }
    public DateTime DataAtualizacao { get; set; }
}