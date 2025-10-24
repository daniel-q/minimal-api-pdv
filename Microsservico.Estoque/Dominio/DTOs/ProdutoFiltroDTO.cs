namespace Microsservico.Estoque.Dominio.DTO;

public class ProdutoFiltroDTO
{
    public int? GrupoId { get; set; }
    public string? GrupoNome { get; set; }
    public bool? Ativo { get; set; }
}
