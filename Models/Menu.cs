using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurante.Models
{
    [Table("Menus")]
    public class Menu
    {
        [Key]
        [Column("menu_id")]
        public int MenuId { get; set; }

        [Required, StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = default!;

        [StringLength(250)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("precio", TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal Precio { get; set; }

        [Required]
        [Column("disponible")]
        public bool Disponible { get; set; } = true;

        public ICollection<PedidoDetalle>? Detalles { get; set; }
    }
}
