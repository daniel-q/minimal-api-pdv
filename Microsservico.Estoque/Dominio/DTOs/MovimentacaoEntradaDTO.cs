namespace Microsservico.Estoque.Dominio.DTO;

public class MovimentacaoEntradaDTO
{
    public int Id { get; set; }
    public int Quantidade { get; set; }

    public decimal PrecoCompra { get; set; }

}