using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsservico.Estoque.Dominio.DTO;
using Microsservico.Estoque.Dominio.Entidades;
using MinimalApiPdv.Infraestrutura.Db;

namespace Microsservico.Estoque.Dominio.Servico;


public class ProdutosServico : IProdutosServico
{
    private readonly PdvContexto _context;

    public ProdutosServico(PdvContexto context)
    {
        _context = context;
    }

    public async Task<List<Produto>> GetProdutosAsync()
    {
        return await _context.Produtos.Include(p => p.Grupo).ToListAsync();
    }

    public async Task<List<Produto>> GetProdutosByGroupAsync(Grupo grupo)
    {

        return await _context.Produtos.Where(p => p.Grupo == grupo).ToListAsync();
    }

    public async Task<Produto?> GetProdutoPorId(int id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task<Produto?> GetProdutoPorCodigoDeBarra(string codigoDeBarra)
    {
        return await _context.Produtos.Where(p => p.CodigoDeBarra == codigoDeBarra).FirstOrDefaultAsync();
    }

    public async Task<Produto> AddProduto(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }
    /* public async Task<bool> EntradaDeProduto(int id, int entrada)
    {
        if (entrada < 0) return false;
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return false;
        produto.EstoqueAtual += entrada;
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
        return true;
    } */
    public async Task<bool> EntradaDeProduto(List<MovimentacaoEntradaDTO> entradas)
    {
        foreach (var entrada in entradas)
        {
            var produto = await _context.Produtos.FindAsync(entrada.Id) ??
                throw new KeyNotFoundException($"Produto ID {entrada.Id} não encontrado.");

            produto.EntradaEstoque(entrada.Quantidade);
            produto.PrecoCompra = entrada.PrecoCompra;
            _context.Update(produto);

        }
        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<bool> SaidaDeProduto(List<MovimentacaoSaidaDTO> saidas)
    {
        foreach (var saida in saidas)
        {
            var produto = await _context.Produtos.FindAsync(saida.Id) ??
                throw new KeyNotFoundException($"Produto ID {saida.Id} não encontrado.");

            produto.SaidaEstoque(saida.Quantidade);
            _context.Update(produto);

        }
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateProduto(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<List<Produto>> FiltrarAsync(ProdutoFiltroDTO filtro)
{
    var query = _context.Produtos
        .Include(p => p.Grupo)
        .AsQueryable();

    if (filtro.GrupoId.HasValue)
        query = query.Where(p => p.GrupoId == filtro.GrupoId);

    if (!string.IsNullOrWhiteSpace(filtro.GrupoNome))
        query = query.Where(p => p.Grupo.Nome.Contains(filtro.GrupoNome));

    if (filtro.Ativo.HasValue)
        query = query.Where(p => p.Ativo == filtro.Ativo);

    return await query.ToListAsync();
}


}
