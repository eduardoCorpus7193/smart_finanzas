using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Models
{
    public class MetaFinanciera
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La cantidad objetivo es necesaria para continuar.")]
        public decimal CantidadObjetivo{ get; set; }

        [Required(ErrorMessage = "La descripción es necesaria para continuar.")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La cantidad actual es necesaria para continuar(si es 0, indícalo).")]
        public decimal CantidadActual { get; set; }

        [Required(ErrorMessage = "La fecha es necesaria para continuar.")]
        public DateTime FechaEstimada { get; set; }

        public decimal Porcentaje { get; set; }

        [Required]
        public int IdUsuario { get; set; }
    }
}
