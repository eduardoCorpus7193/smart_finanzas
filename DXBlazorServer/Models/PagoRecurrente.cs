using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Models
{
    public class PagoRecurrente
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion {  get; set; }

        [Required(ErrorMessage = "La cantidad es necesaria para continuar.")]
        public decimal CantidadAPagar { get; set; }

        [Required(ErrorMessage = "La fecha es necesaria para continuar.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El usuario es necesario para continuar.")]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "La fecha del siguiente pago es necesaria para continuar.")]
        public DateTime SiguientePago { get; set; }

        public bool MesPagado { get; set; }
    }
}
