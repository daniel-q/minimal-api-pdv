using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microsservico.Estoque.Dominio.Entidades;

[Index(nameof(Nome), IsUnique = true)]
public class Grupo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string Nome { get; set; } = default!;

    [StringLength(256)]
    public string? Descricao { get; set; }

    public ICollection<Produto> Produtos { get; set; } = [];
}
