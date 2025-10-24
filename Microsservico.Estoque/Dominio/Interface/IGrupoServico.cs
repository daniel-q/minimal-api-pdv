using Microsservico.Estoque.Dominio.Entidades;


namespace Microsservico.Estoque.Dominio.Servico;

public interface IGrupoServico
{
    Task<List<Grupo>> ListarGrupos();

    Task<Grupo> ListarGrupoPorId(int id);

    Task<Grupo> AdicionarGrupo(int id);
    Task<bool> DeletarGrupo(int id);

}