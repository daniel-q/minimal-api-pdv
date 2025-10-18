using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microsservico.Estoque.Dominio.Entidades;

public class Produto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; } = default!;
    [Required]
    [StringLength(64)]
    public string CodigoDeBarra { get; set; } = default!;
    [Required]
    [StringLength(100)]
    public string Descricao { get; set; } = default!;
    [Required]
    public decimal PrecoVenda { get; set; } = default!;
    public decimal PrecoCompra { get; set; }
    public int EstoqueAtual { get; set; }
    public int GrupoId { get; set; }

    [ForeignKey(nameof(GrupoId))]
    public Grupo Grupo { get; set; } = default!;
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
}