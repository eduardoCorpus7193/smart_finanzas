using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Models
{
    public class Egreso
    {
        public int Id { get; set; }
        [Required( ErrorMessage = "La cantidad es necesaria para continuar.")]
        public decimal CantidadEgreso { get; set; }
        [Required(ErrorMessage = "La fecha es necesaria para continuar.")]
        public DateTime Fecha { get; set; }
        [Required(ErrorMessage = "La categoria es necesaria apra continuar")]
        public int IdCategoria { get; set; }
        [Required(ErrorMessage = "El usuario es necesario para continuar.")]
        public int IdUsuario { get; set; }
    }
}
