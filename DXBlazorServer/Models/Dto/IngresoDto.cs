namespace DXBlazorServer.Models.Dto
{
    // DTO representa un Egreso junto con sus valores de clave foránea 
    public class IngresoDto
    {
        public int Id { get; set; }
        public decimal CantidadIngreso { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }
        public int IdCategoria { get; set; }

        // Campos de conveniencia opcionales (se rellenan si se une/busca)c
        public string? UsuarioNombre { get; set; }
        public string? CategoriaNombre { get; set; }
    }

    public static class IngresoDtoMapper
    {
        public static IngresoDto ToDto(this Ingreso ingreso, Usuario? usuario = null, catIngreso? categoria = null)
        {
            if (ingreso == null) throw new ArgumentNullException(nameof(ingreso));
            return new IngresoDto
            {
                Id = ingreso.Id,
                CantidadIngreso = ingreso.CantidadIngreso,
                Fecha = ingreso.Fecha,
                IdUsuario = ingreso.IdUsuario,
                IdCategoria = ingreso.IdCategoria,
                UsuarioNombre = usuario?.Nombre,
                CategoriaNombre = categoria?.CategoriaIngreso
            };
        }
    }
}