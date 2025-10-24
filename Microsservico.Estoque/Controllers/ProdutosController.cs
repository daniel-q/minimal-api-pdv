using Microsoft.AspNetCore.Mvc;
using Microsservico.Estoque.Dominio.DTO;
using Microsservico.Estoque.Dominio.Entidades;
using Microsservico.Estoque.Dominio.Objetos;
using Microsservico.Estoque.Dominio.Servico;


namespace Microsservico.Estoque.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutosController : ControllerBase
{
    //private readonly PdvContexto _context;
    private readonly IProdutosServico _produtosServico;


    public ProdutosController(ProdutosServico produtosServico)
    {
        _produtosServico = produtosServico;
    }


    /* public ProdutosController(PdvContexto context)
    {
        _context = context;
    } */

    [HttpGet("All")]
    public async Task<IActionResult> ObterTodos()
    {
        var produtos = await _produtosServico.GetProdutosAsync();
        List<ProdutoDTO> produtosDTO = [];
        if (produtos == null)
            return NotFound();

        foreach (var produto in produtos)
        {
            produtosDTO.Add(new ProdutoDTO
            {
                Id = produto.Id,
                CodigoDeBarra = produto.CodigoDeBarra,
                Descricao = produto.Descricao,
                PrecoVenda = produto.PrecoVenda,
                PrecoCompra = produto.PrecoCompra,
                EstoqueAtual = produto.EstoqueAtual,
                GrupoId = produto.GrupoId,
                GrupoNome = produto.Grupo == null ? "" : produto.Grupo.Nome,
                Ativo = produto.Ativo

            });

        }
        // TODO: Validar o tipo de retorno. Se não encontrar a tarefa, retornar NotFound,
        // caso contrário retornar OK com a tarefa encontrada
        return Ok(produtosDTO);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var produto = await _produtosServico.GetProdutoPorId(id);

        if (produto == null)
            return NotFound();
        // TODO: Validar o tipo de retorno. Se não encontrar a tarefa, retornar NotFound,
        // caso contrário retornar OK com a tarefa encontrada

        ProdutoDTO produtoDTO = new ProdutoDTO
        {
            Id = produto.Id,
            CodigoDeBarra = produto.CodigoDeBarra,
            Descricao = produto.Descricao,
            PrecoVenda = produto.PrecoVenda,
            PrecoCompra = produto.PrecoCompra,
            EstoqueAtual = produto.EstoqueAtual,
            GrupoId = produto.GrupoId,
            GrupoNome = produto.Grupo == null ? "" : produto.Grupo.Nome,
            Ativo = produto.Ativo

        };
        return Ok(produtoDTO);
    }

    [HttpPost("Cadastro")]
    public async Task<IActionResult> CadastraProduto(CadastroProdutoDTO produto)
    {
        Produto novoProduto = new Produto
        {
            CodigoDeBarra = produto.Codigo,
            Descricao = produto.Descricao,
            PrecoVenda = produto.PrecoVenda,
            GrupoId = produto.GrupoId,
            Ativo = true,

            EstoqueAtual = 0
        };
        await _produtosServico.AddProduto(novoProduto);

        return Created();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> AtualizarProduto(int id, AtualizarProdutoDTO atualizarProdutoDTO)
    {
        var produto = await _produtosServico.GetProdutoPorId(id);
        if (produto == null) return NotFound();
        if (atualizarProdutoDTO.Codigo != null)
        {
            produto.CodigoDeBarra = atualizarProdutoDTO.Codigo.Valor;
        }
        if (!string.IsNullOrEmpty(atualizarProdutoDTO.Descricao))
        {
            produto.Descricao = atualizarProdutoDTO.Descricao;
        }
        if (atualizarProdutoDTO.PrecoVenda.HasValue)
        {
            produto.PrecoVenda = (decimal)atualizarProdutoDTO.PrecoVenda;
        }
        if (atualizarProdutoDTO.Ativo != null)
        {
            produto.Ativo = (bool)atualizarProdutoDTO.Ativo;
        }
        if (atualizarProdutoDTO.GrupoId != null)
        {
            produto.GrupoId = (int)atualizarProdutoDTO.GrupoId;
        }

        produto.AtualizadoEm = DateTime.UtcNow;
        bool sucesso = await _produtosServico.UpdateProduto(produto);

        if (!sucesso) return NoContent();

        ProdutoDTO produtoDTO = new ProdutoDTO
        {
            Id = produto.Id,
            CodigoDeBarra = produto.CodigoDeBarra,
            Descricao = produto.Descricao,
            PrecoVenda = produto.PrecoVenda,
            PrecoCompra = produto.PrecoCompra,
            EstoqueAtual = produto.EstoqueAtual,
            GrupoId = produto.GrupoId,
            GrupoNome = produto.Grupo == null ? "" : produto.Grupo.Nome,
            Ativo = produto.Ativo


        };

        return Ok(produtoDTO);
    }
    [HttpPost("Entrada")]
    public async Task<IActionResult> EntradaDeProdutos(List<MovimentacaoEntradaDTO> entradas)
    {
        await _produtosServico.EntradaDeProduto(entradas);
        return Ok();
    }
    [HttpPost("Saida")]
    public async Task<IActionResult> SaidaDeProdutos(List<MovimentacaoSaidaDTO> saidas)
    {
        await _produtosServico.SaidaDeProduto(saidas);
        return Ok();
    }

[HttpGet]
public async Task<IActionResult> GetAll([FromQuery] ProdutoFiltroDTO filtro)
{
    var produtos = await _produtosServico.FiltrarAsync(filtro);
    return Ok(produtos);
}
    
    
}
