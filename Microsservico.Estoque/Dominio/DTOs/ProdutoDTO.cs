using Microsservico.Estoque.Dominio.Objetos;

namespace Microsservico.Estoque.Dominio.DTO;

public class ProdutoDTO
{
    public int Id { get; set; } = default!;
    public string CodigoDeBarra { get; set; } = default!;
    public string Descricao { get; set; } = default!;

    public decimal PrecoCompra { get; set; }
    public decimal PrecoVenda { get; set; }
    public int EstoqueAtual { get; set; }
    public int GrupoId { get; set; }
    public string GrupoNome { get; set; } = default!;
    public bool Ativo { get; set; } = default!;

}