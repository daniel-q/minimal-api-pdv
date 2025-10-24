
using Microsservico.Estoque.Dominio.DTO;
using Microsservico.Estoque.Dominio.Entidades;


namespace Microsservico.Estoque.Dominio.Servico;


public interface IProdutosServico
{

    Task<List<Produto>> GetProdutosAsync();
    Task<List<Produto>> GetProdutosByGroupAsync(Grupo grupo);

    Task<Produto?> GetProdutoPorId(int id);

    Task<Produto?> GetProdutoPorCodigoDeBarra(string codigoDeBarra);

    Task<Produto> AddProduto(Produto produto);

    Task<bool> EntradaDeProduto(List<MovimentacaoEntradaDTO> entradas);


    Task<bool> SaidaDeProduto(List<MovimentacaoSaidaDTO> saidas);


    Task<bool> UpdateProduto(Produto produto);

    Task<List<Produto>> FiltrarAsync(ProdutoFiltroDTO filtro);
    


}
