namespace GestionRestaurante.Models.ViewModels
{
    using System.ComponentModel.DataAnnotations;


    public class PedidoItemVM
    {
        [Required]
        public int MenuId { get; set; }

        [Required, Range(1, 9999)]
        public int Cantidad { get; set; } = 1;
    }

    public class PedidoCreateVM
    {
        [Required]
        public int ClienteId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [MinLength(1, ErrorMessage = "Agrega al menos un ítem.")]
        public List<PedidoItemVM> Items { get; set; } = new();
    }
}
