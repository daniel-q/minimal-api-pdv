using Microsservico.Estoque.Dominio.Objetos;

namespace Microsservico.Estoque.Dominio.DTO;

public class AtualizarProdutoDTO
{
    public CodigoDeBarra? Codigo { get; set; } = default!;
    public string? Descricao { get; set; } = default!;

    public decimal? PrecoVenda { get; set; }

    public int? GrupoId { get; set; }
    public bool? Ativo { get; set; }
    

}