using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La contraseña es necesaria para continuar")]
        public string Contrasena { get; set; }
        [Required(ErrorMessage = "La edad es olbigatoria.")]
        public int Edad { get; set; }
        [Required(ErrorMessage = "El saldo inicial es obligatorio (indicar 0 si es el caso).")]
        public decimal Saldo { get; set; }
        [Required(ErrorMessage = "El saldo de ahorro inicial es obligatorio (indicar 0 si es el caso).")]
        public decimal SaldoAhorro { get; set; }
        [Required(ErrorMessage = "El correo es necesario para continuar")]
        public string Correo { get; set; }
        public Boolean Administrador { get; set; } = true;  

        
    }
}   