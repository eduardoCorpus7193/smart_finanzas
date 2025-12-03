using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Models
{
    public class Ingreso
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La cantidad es necesaria para continuar.")]
        public decimal CantidadIngreso { get; set; }
        [Required(ErrorMessage = "La fecha es necesaria para continuar.")]
        public DateTime Fecha { get; set; }
        [Required(ErrorMessage = "La categoría es necesaria para continuar.")]
        public int IdCategoria { get; set; }
        [Required(ErrorMessage = "El usuario es necesario para continuar.")]
        public int IdUsuario { get; set; }
    }
}
