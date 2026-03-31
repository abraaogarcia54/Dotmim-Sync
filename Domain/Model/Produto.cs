namespace DotmimSync.Teste.Domain.Model;

public class Produto
{
    public int ProdutoId { get; set; }
    public int cliente_id { get; set; } 
    public Guid UUID { get; set; }
    public string? SKU { get; set; }
    public string? DESCRICAO { get; set; }
    public decimal? VALOR_VENDA_VAREJO { get; set; }
    public decimal? VALOR_COMPRA { get; set; }
    public decimal? VALOR_CUSTO { get; set; }
    public decimal? ESTOQUEMINIMO { get; set; }
    public byte? ISATIVO { get; set; }
    public DateTime? ALTERACAODATA { get; set; }
}