using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurante.Models
{
    [Table("PedidoDetalles")]
    public class PedidoDetalle
    {
        [Key]
        [Column("detalle_id")]
        public int DetalleId { get; set; }

        [Required]
        [Column("pedido_id")]
        public int PedidoId { get; set; }

        public Pedido? Pedido { get; set; }

        [Required]
        [Column("menu_id")]
        public int MenuId { get; set; }

        public Menu? Menu { get; set; }

        [Required]
        [Column("cantidad")]
        [Range(1, 9999)]
        public int Cantidad { get; set; }

        [Required]
        [Column("precio_unitario", TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal Subtotal { get; set; }
    }
}
