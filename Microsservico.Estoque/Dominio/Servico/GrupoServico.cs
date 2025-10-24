using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsservico.Estoque.Dominio.Entidades;
using MinimalApiPdv.Infraestrutura.Db;

namespace Microsservico.Estoque.Dominio.Servico;


public class GrupoServico : IGrupoServico
{
    private readonly PdvContexto _context;

    public GrupoServico(PdvContexto context)
    {
        _context = context;
    }

    public Task<Grupo> AdicionarGrupo(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeletarGrupo(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Grupo> ListarGrupoPorId(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Grupo>> ListarGrupos()
    {
        return await _context.Grupos.ToListAsync();
    }
}
