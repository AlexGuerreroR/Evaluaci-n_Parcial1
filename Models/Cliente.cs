using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurante.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        [Column("cliente_id")]
        public int ClienteId { get; set; }

        [Required, StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = default!;

        [Required, StringLength(100)]
        [Column("apellido")]
        public string Apellido { get; set; } = default!;

        [Required, StringLength(160)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; } = default!;

        [StringLength(30)]
        [Phone]
        [Column("telefono")]
        public string? Telefono { get; set; }

        public ICollection<Pedido>? Pedidos { get; set; }
    }
}
