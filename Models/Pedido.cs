using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurante.Models
{
    public enum EstadoPedido : byte { Pendiente = 0, Pagado = 1, Anulado = 2 }

    [Table("Pedidos")]
    public class Pedido
    {
        [Key]
        [Column("pedido_id")]
        public int PedidoId { get; set; }

        [Required]
        [Column("cliente_id")]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        [Required]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("estado")]
        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        [Required]
        [Column("total", TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal Total { get; set; }

        public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();
    }
}
