using Microsoft.AspNetCore.Mvc;
using Microsservico.Estoque.Dominio.Servico;
using MinimalApiPdv.Infraestrutura.Db;

namespace Microsservico.Estoque.Controllers;

[ApiController]
[Route("[controller]")]
public class GrupoController : ControllerBase
{
    //private readonly PdvContexto _context;
    private readonly IGrupoServico _grupoServico;


    public GrupoController(GrupoServico grupoServico)
    {
        _grupoServico = grupoServico;
    }


    /* public ProdutosController(PdvContexto context)
    {
        _context = context;
    } */

    [HttpGet("All")]
    public async Task<IActionResult> ObterTodos()
    {
        var tarefa = await _grupoServico.ListarGrupos();

        if (tarefa == null)
            return NotFound();
        // TODO: Validar o tipo de retorno. Se não encontrar a tarefa, retornar NotFound,
        // caso contrário retornar OK com a tarefa encontrada
        return Ok(tarefa);
    }

    /* [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var tarefa = await _produtosServico.GetProdutoPorId(id);

        if (tarefa == null)
            return NotFound();
        // TODO: Validar o tipo de retorno. Se não encontrar a tarefa, retornar NotFound,
        // caso contrário retornar OK com a tarefa encontrada
        return Ok(tarefa);
    } */

    /* [HttpGet("Grupos")]
    public async Task<IActionResult> ObterTodosGrupos()
    {
        
    } */
}
